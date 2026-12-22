<#
  Genera ui/img/fondo-estanterias.svg: un muro frontal de estanterías de madera, de suelo a techo,
  llenas de libros y objetos (relojes, plantas, marcos, globo, jarrones, lámparas).
  Determinista (semilla fija). Uso:  powershell -File ui/tools/generar-estanterias.ps1
  Parámetros: -Seed (otra distribución), -Shelves (baldas por mueble), -Units (muebles visibles)
#>
param(
  [int]$Seed = 5,
  [int]$Shelves = 9,
  [int]$Units = 6,
  [string]$Out = (Join-Path $PSScriptRoot "..\img\fondo-estanterias.svg")
)
$ErrorActionPreference = 'Stop'
$inv = [System.Globalization.CultureInfo]::InvariantCulture
$rnd = New-Object System.Random($Seed)

$VW = 1600; $VH = 1000
$PW = 20            # grosor de los laterales
$IW = 300           # ancho interior de cada mueble
$PITCH = $IW + $PW
$X0 = -40           # el primer lateral queda fuera de pantalla (muro "inmenso", recortado)
$SH = 124           # alto de cada balda (incluye tabla)
$BT = 14            # grosor de la tabla
$CLR  = $SH - $BT     # alto libre para libros
$FLOOR = 952        # donde apoya la balda inferior

$books = @{}     # color -> subtrazados
$shade = New-Object System.Text.StringBuilder     # sombra del canto derecho
$bandC = New-Object System.Text.StringBuilder     # franjas crema
$bandO = New-Object System.Text.StringBuilder     # franjas ocre
$objs  = New-Object System.Text.StringBuilder
$lean  = New-Object System.Text.StringBuilder
$palette = @('#8b2a2f','#a8431a','#5a2a3a','#6f7438','#7a4a2a','#e8b04a','#c2561f','#f0e0c2','#5d6330','#b4471d','#4a1519','#d9a21f','#3d2a1c','#9c6b3a')
function RndF([double]$a,[double]$b) { $a + ($b-$a) * $rnd.NextDouble() }
function RndI([int]$a,[int]$b) { $rnd.Next($a, $b + 1) }
function Fmt([double]$v) { [math]::Round($v, 1).ToString($inv) }
function AddRect([string]$col, [double]$x, [double]$y, [double]$w, [double]$h) {
  if (-not $books.ContainsKey($col)) { $books[$col] = New-Object System.Text.StringBuilder }
  [void]$books[$col].Append(("M{0} {1}h{2}v{3}h-{2}z" -f (Fmt $x),(Fmt $y),(Fmt $w),(Fmt $h)))
}
$objTypes = @('clock','plant','frame','globe','vase','lamp')
$lastObj = ''

for ($u = 0; $u -lt $Units; $u++) {
  $xi = $X0 + $PW + $u * $PITCH
  for ($k = 0; $k -lt $Shelves; $k++) {
    $yb = $FLOOR - $k * $SH                 # borde superior de la tabla = suelo de los libros
    $x = $xi + (RndI 4 12); $xEnd = $xi + $IW - 6
    while ($x -lt $xEnd - 24) {
      $r = $rnd.NextDouble()
      if ($r -lt 0.64) {
        # tanda de libros
        $n = RndI 3 9
        for ($b = 0; $b -lt $n; $b++) {
          $big = $rnd.NextDouble() -lt 0.08
          $w = if ($big) { RndF 30 42 } else { RndF 12 27 }
          if ($x + $w -gt $xEnd) { break }
          $h = $CLR * (RndF 0.60 0.97); if ($big) { $h = $CLR * (RndF 0.80 0.97) }
          $col = $palette[$rnd.Next($palette.Length)]
          AddRect $col $x ($yb - $h) $w $h
          [void]$shade.Append(("M{0} {1}h3v{2}h-3z" -f (Fmt ($x + $w - 3)),(Fmt ($yb - $h)),(Fmt $h)))
          if ($w -ge 16) {
            [void]$bandC.Append(("M{0} {1}h{2}v3h-{2}z" -f (Fmt $x),(Fmt ($yb - $h + 8)),(Fmt $w)))
            [void]$bandO.Append(("M{0} {1}h{2}v2h-{2}z" -f (Fmt $x),(Fmt ($yb - 14)),(Fmt $w)))
          }
          $x += $w + (RndF 0 1.2)
        }
        if ($rnd.NextDouble() -lt 0.33 -and $x + 60 -lt $xEnd) {
          # libro inclinado apoyado en el siguiente hueco
          $w = RndF 14 24; $h = $CLR * (RndF 0.78 0.95); $ang = RndF 10 22
          $col = $palette[$rnd.Next($palette.Length)]
          [void]$lean.Append(("<rect x=`"{0}`" y=`"{1}`" width=`"{2}`" height=`"{3}`" fill=`"{4}`" transform=`"rotate({5} {0} {6})`"/>" -f (Fmt $x),(Fmt ($yb - $h)),(Fmt $w),(Fmt $h),$col,(Fmt $ang),(Fmt $yb)))
          $x += $h * [math]::Sin($ang * [math]::PI / 180) + $w * 0.9 + 4
        }
      } elseif ($r -lt 0.78) {
        # pila de libros tumbados
        $n = RndI 2 4; $y = $yb; $wBase = RndF 72 108
        for ($b = 0; $b -lt $n; $b++) {
          $hh = RndF 11 17; $ww = $wBase - (RndF 0 12); $off = RndF -3 5
          if ($x + $ww + 6 -gt $xEnd) { break }
          $y -= $hh
          $col = $palette[$rnd.Next($palette.Length)]
          AddRect $col ($x + $off) $y $ww $hh
          [void]$bandC.Append(("M{0} {1}h3v{2}h-3z" -f (Fmt ($x + $off + $ww - 6)),(Fmt $y),(Fmt $hh)))
        }
        $x += $wBase + 10
      } elseif ($r -lt 0.93) {
        # objeto decorativo
        do { $t = $objTypes[$rnd.Next($objTypes.Length)] } while ($t -eq $lastObj)
        $lastObj = $t
        $wObj = switch ($t) { 'clock' { 50 } 'plant' { 60 } 'frame' { 56 } 'globe' { 58 } 'vase' { 40 } 'lamp' { 46 } }
        $sc = RndF 0.82 1.0
        if ($x + $wObj * $sc -gt $xEnd) { $x += 20; continue }
        $color = if ($t -eq 'vase') { @('#8b2a2f','#a8431a','#5a2a3a','#d9a21f')[$rnd.Next(4)] } else { '#000' }
        [void]$objs.Append(("<use href=`"#o-{0}`" transform=`"translate({1} {2}) scale({3})`" color=`"{4}`"/>" -f $t,(Fmt $x),(Fmt $yb),(Fmt $sc),$color))
        $x += $wObj * $sc + (RndF 4 12)
      } else {
        $x += RndF 14 38
      }
    }
  }
}

$sb = New-Object System.Text.StringBuilder
[void]$sb.Append(@"
<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 $VW $VH" preserveAspectRatio="xMidYMid slice" role="img" aria-label="Un muro de estanterías de madera, de suelo a techo, lleno de libros, relojes, plantas y marcos">
<defs>
  <linearGradient id="wood" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#b06a36"/><stop offset=".5" stop-color="#8a4d26"/><stop offset="1" stop-color="#5a2e14"/></linearGradient>
  <linearGradient id="side" x1="0" y1="0" x2="1" y2="0"><stop offset="0" stop-color="#6b3519"/><stop offset=".5" stop-color="#8f5128"/><stop offset="1" stop-color="#5a2e14"/></linearGradient>
  <linearGradient id="back" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#1b0e08"/><stop offset="1" stop-color="#35190d"/></linearGradient>
  <linearGradient id="shd" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#000" stop-opacity=".55"/><stop offset="1" stop-color="#000" stop-opacity="0"/></linearGradient>
  <radialGradient id="halo" cx="50%" cy="50%" r="50%"><stop offset="0" stop-color="#ffd98a" stop-opacity=".5"/><stop offset="1" stop-color="#e0a43a" stop-opacity="0"/></radialGradient>
  <g id="o-clock"><rect x="4" y="-4" width="42" height="4" rx="1" fill="#5a2e14"/><circle cx="25" cy="-28" r="23" fill="#7a4a2a"/><circle cx="25" cy="-28" r="19" fill="#f0e0c2"/><path d="M25 -28V-42M25 -28L35 -22" stroke="#2b1810" stroke-width="2.5" stroke-linecap="round"/><path d="M25 -46v3M25 -13v3M7 -28h3M40 -28h3" stroke="#5b4030" stroke-width="2"/></g>
  <g id="o-plant"><path d="M12 0L48 0L44 -26L16 -26Z" fill="#b4471d"/><rect x="10" y="-31" width="40" height="6" rx="1" fill="#8a3314"/><ellipse cx="30" cy="-56" rx="9" ry="22" fill="#6f7438"/><ellipse cx="18" cy="-50" rx="8" ry="18" transform="rotate(-35 18 -50)" fill="#5d6330"/><ellipse cx="42" cy="-50" rx="8" ry="18" transform="rotate(35 42 -50)" fill="#6f7438"/><ellipse cx="30" cy="-64" rx="6" ry="12" fill="#5d6330"/></g>
  <g id="o-frame"><rect x="2" y="-66" width="52" height="62" rx="2" fill="#5a2e14"/><rect x="8" y="-60" width="40" height="50" fill="#f0e0c2"/><path d="M8 -22l12 -16 10 10 8 -12 10 18v10H8z" fill="#8b2a2f"/><circle cx="36" cy="-48" r="5" fill="#e0a43a"/><path d="M20 -4l-6 4h28l-6 -4z" fill="#3d1f0f"/></g>
  <g id="o-globe"><path d="M14 0h30l-6 -8h-18z" fill="#3d1f0f"/><rect x="27" y="-24" width="4" height="16" fill="#3d1f0f"/><circle cx="29" cy="-52" r="28" fill="#b97a1c"/><path d="M16 -62c6-6 12-4 14 2s-4 10-10 10-8-6-4-12zM34 -48c6-2 10 2 8 8s-8 6-10 2 0-8 2-10z" fill="#5d6330"/><ellipse cx="29" cy="-52" rx="30" ry="9" fill="none" stroke="#3d1f0f" stroke-width="2" transform="rotate(-20 29 -52)"/></g>
  <g id="o-vase"><path d="M14 0C4 -10 2 -30 12 -44L12 -64L28 -64L28 -44C38 -30 36 -10 26 0Z" fill="currentColor"/><path d="M12 -64h16" stroke="#e0a43a" stroke-width="4"/><path d="M9 -26h22" stroke="#e0a43a" stroke-width="3"/></g>
  <g id="o-lamp"><circle cx="23" cy="-68" r="72" fill="url(#halo)"/><path d="M14 0h18l-3 -10h-12z" fill="#3d1f0f"/><rect x="21" y="-52" width="4" height="42" fill="#3d1f0f"/><path d="M6 -52L40 -52L32 -86L14 -86Z" fill="#e0a43a"/><path d="M14 -86L32 -86L30 -80L16 -80Z" fill="#ffe9b0" opacity=".8"/></g>
</defs>
<rect width="$VW" height="$VH" fill="#2b1018"/>
"@)
# fondo interior de cada balda
for ($u = 0; $u -lt $Units; $u++) {
  $xi = $X0 + $PW + $u * $PITCH
  [void]$sb.Append(("<rect x=`"{0}`" y=`"-60`" width=`"{1}`" height=`"{2}`" fill=`"url(#back)`"/>`n" -f $xi,$IW,($FLOOR + 70)))
}
# libros y objetos
foreach ($c in $books.Keys) { [void]$sb.Append(("<path fill=`"{0}`" d=`"{1}`"/>`n" -f $c, $books[$c].ToString())) }
[void]$sb.Append(("<path fill=`"#000`" fill-opacity=`".22`" d=`"{0}`"/>`n" -f $shade.ToString()))
[void]$sb.Append(("<path fill=`"#f0e0c2`" fill-opacity=`".5`" d=`"{0}`"/>`n" -f $bandC.ToString()))
[void]$sb.Append(("<path fill=`"#e0a43a`" fill-opacity=`".7`" d=`"{0}`"/>`n" -f $bandO.ToString()))
[void]$sb.Append($lean.ToString()); [void]$sb.Append("`n"); [void]$sb.Append($objs.ToString()); [void]$sb.Append("`n")
# sombras bajo cada tabla + tablas
for ($u = 0; $u -lt $Units; $u++) {
  $xi = $X0 + $PW + $u * $PITCH
  for ($k = 0; $k -lt $Shelves; $k++) {
    $yb = $FLOOR - $k * $SH
    [void]$sb.Append(("<rect x=`"{0}`" y=`"{1}`" width=`"{2}`" height=`"22`" fill=`"url(#shd)`"/><rect x=`"{0}`" y=`"{1}`" width=`"{2}`" height=`"{3}`" fill=`"url(#wood)`"/>`n" -f $xi,$yb,$IW,$BT))
  }
}
# laterales (compartidos) y zócalo
for ($u = 0; $u -le $Units; $u++) {
  $xp = $X0 + $u * $PITCH
  [void]$sb.Append(("<rect x=`"{0}`" y=`"-60`" width=`"{1}`" height=`"{2}`" fill=`"url(#side)`"/>`n" -f $xp,$PW,($VH + 80)))
}
[void]$sb.Append(("<rect x=`"-60`" y=`"{0}`" width=`"{1}`" height=`"{2}`" fill=`"#2b1810`"/><rect x=`"-60`" y=`"{0}`" width=`"{1}`" height=`"4`" fill=`"#a8622f`" opacity=`".7`"/>`n" -f ($FLOOR + $BT),($VW + 400),($VH - $FLOOR)))
[void]$sb.Append("</svg>`n")
[System.IO.File]::WriteAllText($Out, $sb.ToString(), (New-Object System.Text.UTF8Encoding($false)))
"Generado {0} ({1:N0} KB)" -f (Resolve-Path $Out), ((Get-Item $Out).Length/1KB)
