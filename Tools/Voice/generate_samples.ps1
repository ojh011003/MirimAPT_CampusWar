param([string]$Id, [switch]$Take2, [switch]$Take3, [switch]$GrandmotherHusky,
    [ValidateSet('husky', 'gravelly')][string]$GrandmotherTone)
if ($GrandmotherTone) { $GrandmotherHusky = $true } else { $GrandmotherTone = 'husky' }
$ErrorActionPreference = 'Stop'
$root = (Resolve-Path (Join-Path $PSScriptRoot '../..')).Path
$profiles = Get-Content -Raw -Encoding UTF8 (Join-Path $PSScriptRoot 'profiles.json') | ConvertFrom-Json
$lines = Get-Content -Raw -Encoding UTF8 (Join-Path $PSScriptRoot 'lines.json') | ConvertFrom-Json
$ids = @($profiles.speakers.psobject.Properties.Value.sampleIds)
if (($Take2 -and $Take3) -or ($GrandmotherHusky -and ($Take2 -or $Take3))) { throw 'Select one take.' }
if ($GrandmotherHusky) { $ids = @('MIR_01_08') }
if ($Take2 -or $Take3 -or $GrandmotherHusky) {
    $direction = Get-Content -Raw -Encoding UTF8 (Join-Path $PSScriptRoot 'direction-v2.json') | ConvertFrom-Json
}
if ($Take3 -or $GrandmotherHusky) {
    $performance = Get-Content -Raw -Encoding UTF8 (Join-Path $PSScriptRoot 'direction-v3.json') | ConvertFrom-Json
    $profiles.model = if ($GrandmotherHusky) { 'gpt-realtime-2.1-mini' } else { $performance.model }
    $direction.common = $performance.common
    $direction.lines = $performance.lines
}
if ($Id) {
    if ($Id -notin $ids) { throw 'Unknown sample ID' }
    $ids = @($Id)
}
$keyFile = Join-Path $root 'Library/Voice/.env.local'
$key = $env:OPENAI_API_KEY
if (Test-Path -LiteralPath $keyFile) {
    foreach ($entry in [IO.File]::ReadAllLines($keyFile)) {
        if ($entry -match '^OPENAI_API_KEY=(sk-[A-Za-z0-9_-]+)$') { $key = $Matches[1]; break }
    }
}
if (-not $key) { throw 'OPENAI_API_KEY missing' }
function Send-Event($message) {
    $bytes = [Text.Encoding]::UTF8.GetBytes(($message | ConvertTo-Json -Depth 12 -Compress))
    $ws.SendAsync([ArraySegment[byte]]::new($bytes), 'Text', $true, $timeout.Token).GetAwaiter().GetResult() | Out-Null
}
function Read-Event {
    $packet = [IO.MemoryStream]::new()
    try {
        do {
            $frame = $ws.ReceiveAsync([ArraySegment[byte]]::new($buffer), $timeout.Token).GetAwaiter().GetResult()
            if ($frame.MessageType -eq 'Close') { throw "Socket closed: $($frame.CloseStatus)" }
            $packet.Write($buffer, 0, $frame.Count)
        } until ($frame.EndOfMessage)
        return ([Text.Encoding]::UTF8.GetString($packet.ToArray()) | ConvertFrom-Json)
    } finally { $packet.Dispose() }
}
foreach ($line in $lines) {
    if ($line.id -notin $ids) { continue }
    $target = Join-Path $root $line.path
    if ($Take2) {
        $target = Join-Path $root ("Library/Voice/take2/" + $line.speaker + "/" + $line.id + ".wav")
    }
    if ($Take3) {
        $target = Join-Path $PSScriptRoot ("auditions/take3/" + $line.speaker + "/" + $line.id + ".wav")
    }
    if ($GrandmotherHusky) {
        $target = Join-Path $PSScriptRoot ("auditions/realtime-mini-$GrandmotherTone/" + $line.speaker + "/" + $line.id + ".wav")
    }
    if (Test-Path -LiteralPath $target) { Write-Output "Existing $($line.id)"; continue }
    $profile = $profiles.speakers.($line.speaker)
    $ws = [Net.WebSockets.ClientWebSocket]::new()
    $timeout = [Threading.CancellationTokenSource]::new(75000)
    $pcm = [IO.MemoryStream]::new()
    $temp = Join-Path $root ('Library/Voice/' + [guid]::NewGuid() + '.pcm')
    try {
        $ws.Options.SetRequestHeader('Authorization', "Bearer $key")
        $uri = [uri]("wss://api.openai.com/v1/realtime?model=" + $profiles.model)
        $ws.ConnectAsync($uri, $timeout.Token).GetAwaiter().GetResult() | Out-Null
        $buffer = [byte[]]::new(32768)
        $instruction = "$($profiles.common) $($profile.instructions) 상황: $($line.situation)"
        $inputText = $line.text
        if ($Take2 -or $Take3 -or $GrandmotherHusky) {
            $instruction = "$($direction.common) $($direction.speakers.($line.speaker)) $($direction.lines.($line.id)) 연기 설명은 묵독한다. 사용자 메시지의 <line> 태그 안에 있는 한국어만 그대로 한 번 발화한 직후 녹음을 끝낸다."
            $inputText = "<line>$($line.text)</line>"
            if ($GrandmotherTone -eq 'gravelly') {
                $instruction += ' 동네에서 오래 살아 경비원을 식구처럼 챙기는 할머니. 낮은 가슴소리가 잘 울리고 모음마다 굵고 자글자글한 결이 뚜렷한 걸걸한 음색이다. 고마워는 낮고 투박하게 툭 건넨다. 커피값을 손에 꼭 쥐여 주듯 뒷말을 붙인다. 말끝까지 굵은 결은 그대로 두고 정은 억양으로 전한다. 일상적인 대화 크기로, 기침이나 추임새 없이.'
            } elseif ($GrandmotherHusky) {
                $instruction += ' 노년 여성의 낮고 살짝 쉰 음색. 첫 고마움은 목이 조금 잠겨 거친 숨결이 모음에 묻어난다. 커피를 권할 때는 입가가 살짝 풀려 한결 환해지지만 까슬한 결은 남는다. 말을 건네는 상대는 바로 앞에 있다. 기침이나 추임새 없이 원문만 말한다.'
            }
        }
        Send-Event @{type='response.create';response=@{
            output_modalities=@('audio');instructions=$instruction;max_output_tokens=512
            audio=@{output=@{voice=$profile.voice;format=@{type='audio/pcm';rate=24000}}}
            input=@(@{type='message';role='user';content=@(@{type='input_text';text=$inputText})})
        }}
        $transcript = ''
        do {
            $event = Read-Event
            switch ($event.type) {
                'error' { throw "OpenAI: $($event.error.code) $($event.error.message)" }
                'response.output_audio.delta' {
                    $chunk = [Convert]::FromBase64String($event.delta)
                    $pcm.Write($chunk,0,$chunk.Length)
                }
                'response.output_audio_transcript.done' { $transcript = $event.transcript }
            }
        } until ($event.type -eq 'response.done')
        if ($event.response.status -ne 'completed') { throw ($event.response.status_details | ConvertTo-Json -Compress) }
        $strip = '[\p{P}\s]'
        if (-not $pcm.Length -or ($transcript.Normalize() -replace $strip) -cne ($line.text.Normalize() -replace $strip)) {
            throw "Transcript mismatch or missing audio for $($line.id): $transcript"
        }
        [IO.File]::WriteAllBytes($temp,$pcm.ToArray())
        & node (Join-Path $PSScriptRoot 'finish.mjs') $temp $target $profile.voice
        if ($LASTEXITCODE) { throw "Audio processing failed for $($line.id)" }
        Write-Output "Saved $($line.id)"
    } finally {
        $ws.Dispose()
        $pcm.Dispose()
        $timeout.Dispose()
        if (Test-Path -LiteralPath $temp) { Remove-Item -LiteralPath $temp }
    }
}
