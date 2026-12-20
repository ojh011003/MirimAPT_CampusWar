Add-Type -AssemblyName System.Drawing
$b=New-Object Drawing.Bitmap 512,1024
$g=[Drawing.Graphics]::FromImage($b)
$g.TextRenderingHint='AntiAliasGridFit'
$g.SmoothingMode='AntiAlias'
$fmt=New-Object Drawing.StringFormat
$fmt.Alignment='Center'
$fmt.LineAlignment='Center'
function Draw-PanelText($message,$y,$size,$color,$stretch){
 $font=New-Object Drawing.Font('Malgun Gothic',$size,[Drawing.FontStyle]::Bold,[Drawing.GraphicsUnit]::Pixel)
 $g.TranslateTransform(256,$y)
 $g.ScaleTransform(1,$stretch)
 $g.DrawString($message,$font,$color,0,0,$fmt)
 $g.ResetTransform()
 $font.Dispose()
}
$ink=[Drawing.Brushes]::Black
$paper=[Drawing.Brushes]::AntiqueWhite
$g.Clear([Drawing.Color]::AntiqueWhite)
$rows=@('관리사무소  |  안내','재활용품 분리배출','매주 수요일  저녁','지정 장소 이용','미림아파트  |  공지','외부 차량 방문 시','경비실에 먼저','문의해 주세요')
for($i=0;$i -lt 8;$i++){
 $y=$i*128
 $color=[Drawing.Brushes]::DarkSlateGray
 if(($i%4) -eq 0){$g.FillRectangle($color,0,$y,512,128);$color=$paper}
 if(($i%4) -eq 1){$color=[Drawing.Brushes]::Maroon}
 Draw-PanelText $rows[$i] ($y+60) 42 $color 1.35
}
$b.Save((Join-Path $PSScriptRoot 'Notice.png'),[Drawing.Imaging.ImageFormat]::Png)
$g.Dispose()
$b.Dispose()