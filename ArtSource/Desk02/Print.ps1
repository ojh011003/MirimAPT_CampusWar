Add-Type -AssemblyName System.Drawing
$b=New-Object Drawing.Bitmap 2048,2048
$g=[Drawing.Graphics]::FromImage($b)
$g.TextRenderingHint='AntiAliasGridFit'
$g.SmoothingMode='AntiAlias'
$fmt=New-Object Drawing.StringFormat
$fmt.Alignment='Center'
$fmt.LineAlignment='Center'
function brush($c){New-Object Drawing.SolidBrush([Drawing.ColorTranslator]::FromHtml('#'+$c))}
$ink=brush '292d2a'
$red=brush 'a02818'
$blue=brush '204877'
$paper=brush 'eee5c9'
$white=brush 'f5f0de'
$dark=brush '343638'
function rect($x,$y,$w,$h,$c){$g.FillRectangle($c,$x,$y,$w,$h)}
function txt($x,$y,$s,$msg,$c){
 $font=New-Object Drawing.Font('Malgun Gothic',$s,[Drawing.FontStyle]::Bold,[Drawing.GraphicsUnit]::Pixel)
 $g.DrawString([string]$msg,$font,$c,$x,$y,$fmt)
 $font.Dispose()
}
$g.Clear([Drawing.Color]::AntiqueWhite)
$rand=[Random]::new(581)
foreach($side in 0,1){
 $x=512*$side
 rect $x 0 512 736 $paper
 txt ($x+256) 66 39 @('야 간 근 무 일 지','순 찰 점 검 표')[$side] $ink
 txt ($x+254) 127 19 '미림아파트       12 월 20 일       야간조' $ink
 foreach($a in 27,124,361,482){rect ($x+$a) 164 2 507 $ink}
 foreach($i in 0..10){rect ($x+27) (164+50*$i) 457 2 $ink}
 txt ($x+76) 189 18 '시 각' $ink
 txt ($x+242) 189 18 '인 수 인 계    /    비 고' $ink
 txt ($x+422) 189 18 '확 인' $ink
 foreach($i in 0..6){
  $y=239+50*$i
  txt ($x+76) $y 21 (('{0:D2}' -f ((18+$i)%24))+':00') $blue
  $msg=@('교대 근무 시작','택배 보관','지하 주차장','현관등 점검','단지 순찰','기계실 확인','이상 없음')[$i]
  if($side){$msg=@('101동 1층','102동 계단','103동 후문','놀이터','분리수거장','주차장 입구','경비실 복귀')[$i]}
  txt ($x+231) $y 20 $msg $blue
  $g.DrawLines([Drawing.Pens]::Navy,[Drawing.Point[]]@([Drawing.Point]::new(398,$y),[Drawing.Point]::new(410,($y+9)),[Drawing.Point]::new((438+$rand.Next(12)),($y-13))))
 }
 $g.DrawEllipse([Drawing.Pens]::Firebrick,385,605,62,62)
 txt ($x+414) 635 19 '당직' $red
}
foreach($i in 0..2){
 $x=1024+168*$i
 rect $x 0 168 720 (brush 'e8b74c')
 foreach($u in 10,155){rect ($x+$u) 15 3 690 $red}
 foreach($y in 18,698){rect ($x+10) $y 145 3 $red}
 txt ($x+84) 90 88 @('鎭','守','安')[$i] $red
 $pen=New-Object Drawing.Pen($red,8)
 $g.DrawLine($pen,($x+85),158,($x+79),551)
 foreach($k in 0..6){
  $y=178+51*$k
  $g.DrawLines($pen,[Drawing.Point[]]@([Drawing.Point]::new(($x+27),($y+$rand.Next(29))),[Drawing.Point]::new(($x+66),($y-9)),[Drawing.Point]::new(($x+121),($y+21)),[Drawing.Point]::new(($x+94),($y+45))))
 }
 rect ($x+34) 562 100 106 $red
 txt ($x+84) 613 70 '印' $paper
}
rect 1536 0 512 720 $white
rect 1548 20 488 85 $ink
txt 1792 59 44 '미림  |  택배 보관' $white
txt 1792 173 58 '102동   102호' $ink
txt 1792 257 31 '경비실 위탁  /  방문 수령' $ink
rect 1568 307 450 5 $ink
txt 1792 362 33 '취 급 주 의      ↑ ↑' $red
for($x=1578;$x -lt 2003;$x+=8){rect $x 430 ($rand.Next(1,7)) 137 $ink}
txt 1792 609 28 'M R   -   B 1   -   0 1 7' $ink
txt 1792 667 21 '수령 후 대장에 서명해 주세요' $ink
$rows=@('Esc 1 2 3 4 5 6 7 8 9 0 - = ← Ins Del','Tab Q W E R T Y U I O P [ ] \ ↑ End','Caps A S D F G H J K L ; : Enter ← ↓ →','Shift Z X C V B N M , . / Shift Home PgUp PgDn Fn','Ctrl ▣ Alt 한자 _ _ _ _ _ _ 한영 Alt Ctrl ◀ ▼ ▶')
rect 0 768 1536 480 $dark
foreach($h in 0..4){
 $line=$rows[$h].Split(' ')
 foreach($i in 0..15){$k=$line[$i];if($k -ne '_'){txt (48+$i*96) (814+$h*96) $(if($k.Length -gt 2){26}else{48}) $k $white}}
}
rect 1536 768 512 512 $paper
foreach($h in 0..3){foreach($i in 0..2){txt (1600+128*$i) (828+128*$h) 74 @('1','2','3','4','5','6','7','8','9','*','0','#')[($h*3+$i)] $ink}}
rect 0 1280 560 384 $white
rect 0 1280 560 76 $red
txt 280 1318 42 '12 월    |    미림아파트' $white
foreach($i in 0..6){txt (49+$i*77) 1375 22 '일월화수목금토'[$i] $ink}
foreach($i in 1..31){
 $k=$i+1;$x=49+($k%7)*77;$y=1424+50*[Math]::Floor($k/7)
 txt $x $y 28 $i $(if($k%7 -eq 0){$red}else{$ink})
 if($i -eq 20){$g.DrawEllipse([Drawing.Pens]::Firebrick,($x-24),($y-21),48,43)}
}
rect 576 1280 448 125 (brush '8e9f82')
txt 800 1341 55 'TEL  01   23:47' $ink
rect 576 1420 448 90 $red
txt 800 1463 43 '경 비 실   |   내 선' $white
rect 576 1536 448 100 $ink
txt 800 1584 52 'M I R I M  •  07' $paper
foreach($h in 0..2){foreach($i in 0..5){$x=1024+$i*164;$y=1280+$h*110;rect $x $y 164 110 $paper;txt ($x+82) ($y+55) 47 (''+($h+1)+'0'+(6-$i)) $ink}}
for($i=0;$i -lt 33000;$i++){rect ($rand.Next(2048)) ($rand.Next(1664)) 1 1 ([Drawing.Brushes]::Tan)}
$b.Save((Join-Path $PSScriptRoot 'Print.png'),[Drawing.Imaging.ImageFormat]::Png)
$g.Dispose()
$b.Dispose()