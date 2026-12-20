$ErrorActionPreference = 'Stop'
$localKey = Join-Path $PSScriptRoot '../../Library/Voice/.env.local'
$key = if (Test-Path -LiteralPath $localKey) {
    foreach ($entry in [IO.File]::ReadAllLines($localKey)) {
        if ($entry -match '^OPENAI_API_KEY=(sk-[A-Za-z0-9_-]+)$') { $Matches[1]; break }
    }
}
if (-not $key) { $key = $env:OPENAI_API_KEY }
if (-not $key) {
    $key = [Environment]::GetEnvironmentVariable('OPENAI_API_KEY', 'User')
}
if (-not $key) {
    Write-Output 'OPENAI_API_KEY is missing. Model access has not been checked.'
    exit 2
}
$model = (Get-Content -Raw -Encoding UTF8 (Join-Path $PSScriptRoot 'profiles.json') | ConvertFrom-Json).model
$uri = 'https://api.openai.com/v1/models/' + [Uri]::EscapeDataString($model)
try {
    $result = Invoke-RestMethod -Method Get -Uri $uri -Headers @{ Authorization = "Bearer $key" } -MaximumRedirection 0 -TimeoutSec 20
    if ($result.id -ne $model) { throw 'Unexpected model response' }
    Write-Output "Model visible to API project: $model"
} catch {
    Write-Error ("Model lookup failed (HTTP " + [int]$_.Exception.Response.StatusCode + ").")
    exit 1
}
