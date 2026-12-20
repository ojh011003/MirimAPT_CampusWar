Add-Type -AssemblyName System.Drawing
$b=New-Object Drawing.Bitmap 512,4096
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
$g.FillRectangle($ink,0,0,512,256)
Draw-PanelText 'B1   |   동력 분전반' 120 49 $paper 2.35
$g.FillRectangle([Drawing.Brushes]::Gold,0,256,512,256)
$g.DrawRectangle([Drawing.Pens]::Black,10,262,491,243)
$g.ScaleTransform(1,.58)
$g.FillPolygon($ink,[Drawing.Point[]]@('256,464','120,679','392,679'))
$g.FillPolygon([Drawing.Brushes]::Gold,[Drawing.Point[]]@('256,490','146,666','366,666'))
$g.FillPolygon($ink,[Drawing.Point[]]@('256,518','222,590','253,586','244,647','295,562','261,566','281,518'))
$g.ResetTransform()
Draw-PanelText '감 전 주 의' 441 78 $ink .86
Draw-PanelText '관계자 외 조작 금지' 489 34 $ink .82
$rows=@('01  조명','02  복도','03  환기','04  펌프','05  비상','06  주전원','AC 220V','미림아파트    |    지하 기계실    DB - 01','차 단 기     회 로 표','01   조명      02   복도','03   환기      04   펌프','05   비상      06   주전원','관리사무소   전기 안전 점검','설비번호   B1 - 017')
for($i=0;$i -lt 14;$i++){
 $y=($i+2)*256
 $g.FillRectangle($ink,4,($y+5),504,246)
 $g.FillRectangle($paper,9,($y+14),494,228)
 $col=$ink
 if($i -eq 5){$col=[Drawing.Brushes]::DarkRed}
 $size=[Math]::Min(87,[int](495/($rows[$i].Length*.84)))
 Draw-PanelText $rows[$i] ($y+119) $size $col (130/$size)
}
$b.Save((Join-Path $PSScriptRoot 'Markings.png'),[Drawing.Imaging.ImageFormat]::Png)
$g.Dispose()
$b.Dispose()