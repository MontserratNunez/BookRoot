<#
  Genera ui/img/fondo-pasillo.svg: un salón de biblioteca inmenso en perspectiva de un punto de fuga (alternativa de fondo).
  Determinista (semilla fija): el mismo script produce siempre la misma imagen.
  Uso:  powershell -File ui/tools/generar-pasillo.ps1
  Parámetros útiles: -Slices (profundidad), -Levels (alto de estantería), -Seed
#>
param(
  [int]$Slices = 14,
  [int]$Levels = 16,
  [int]$Seed = 11,
  [string]$Out = (Join-Path $PSScriptRoot "..\img\fondo-pasillo.svg")
)
$ErrorActionPreference = 'Stop'
$inv = [System.Globalization.CultureInfo]::InvariantCulture
$rnd = New-Object System.Random($Seed)

# ── Geometría ──────────────────────────────────────────────
$VW = 1600; $VH = 1000
$VPx = 800; $VPy = 430
$W0 = 1250.0        # semiancho del salón en z=0
$T0 = 900.0         # altura sobre el punto de fuga (techo)
$B0 = 570.0         # profundidad bajo el punto de fuga (suelo)
$K  = 0.38          # factor de perspectiva: s(z) = 1 / (1 + K z)
function S([double]$z) { 1.0 / (1.0 + $K * $z) }
function PX([double]$side, [double]$z) { [int][math]::Round($VPx + $side * $W0 * (S $z)) }              # side = -1 izquierda, +1 derecha
function PY([double]$f, [double]$z)    { [int][math]::Round($VPy + (-$T0 + $f * ($T0 + $B0)) * (S $z)) }  # f: 0 techo … 1 suelo

# ── Color ──────────────────────────────────────────────────
function Hex2Rgb([string]$h) { $h = $h.TrimStart('#'); @([Convert]::ToInt32($h.Substring(0,2),16), [Convert]::ToInt32($h.Substring(2,2),16), [Convert]::ToInt32($h.Substring(4,2),16)) }
function Mix([string]$a, [string]$b, [double]$t) {
  $x = Hex2Rgb $a; $y = Hex2Rgb $b
  $r = [int]($x[0] + ($y[0]-$x[0])*$t); $g = [int]($x[1] + ($y[1]-$x[1])*$t); $bl = [int]($x[2] + ($y[2]-$x[2])*$t)
  '#{0:x2}{1:x2}{2:x2}' -f $r,$g,$bl
}
$palette = @('#8b2a2f','#a8431a','#5a2a3a','#6f7438','#7a4a2a','#e8b04a','#c2561f','#f0e0c2','#5d6330','#b4471d','#4a1519','#d9a21f')
$fog = '#2b1810'
$zMax = [double]$Slices

# Número de lomos por tramo (más detalle cerca, menos lejos)
function SpinesFor([int]$i) { if ($i -lt 3) { 16 } elseif ($i -lt 6) { 11 } elseif ($i -lt 9) { 7 } elseif ($i -lt 12) { 4 } else { 3 } }

$paths = @{}   # color -> StringBuilder de subtrazados
function AddQuad([string]$color, [int[]]$p) {
  if (-not $paths.ContainsKey($color)) { $paths[$color] = New-Object System.Text.StringBuilder }
  [void]$paths[$color].Append(("M{0} {1}L{2} {3}L{4} {5}L{6} {7}Z" -f $p[0],$p[1],$p[2],$p[3],$p[4],$p[5],$p[6],$p[7]))
}
$boards = New-Object System.Text.StringBuilder

foreach ($side in @(-1, 1)) {
  for ($i = 0; $i -lt $Slices; $i++) {
    $za = [double]$i; $zb = [double]($i + 1)
    # ¿el tramo cae dentro del encuadre? (rápido: x del borde cercano)
    $xNear = PX $side $za; $xFar = PX $side $zb
    if (($side -lt 0 -and $xFar -lt -60) -or ($side -gt 0 -and $xFar -gt ($VW + 60))) { continue }
    $n = SpinesFor $i
    for ($j = 0; $j -lt $Levels; $j++) {
      $fTopLevel = $j / [double]$Levels; $fBotLevel = ($j + 1) / [double]$Levels
      $yA = PY $fBotLevel $za; $yB = PY $fBotLevel $zb
      $yTopA = PY $fTopLevel $za
      if ($yA -lt -80 -or $yTopA -gt ($VH + 80)) { continue }          # fuera de pantalla
      $lvl = 1.0 / $Levels
      $fShelf = $fBotLevel - $lvl * 0.10                               # tabla de la balda (10 % del nivel)
      # tabla
      [void]$boards.Append(("M{0} {1}L{2} {3}L{4} {5}L{6} {7}Z" -f (PX $side $za),(PY $fShelf $za),(PX $side $zb),(PY $fShelf $zb),(PX $side $zb),(PY $fBotLevel $zb),(PX $side $za),(PY $fBotLevel $za)))
      # lomos: ancho aleatorio normalizado
      $w = 1..$n | ForEach-Object { 0.5 + $rnd.NextDouble() }
      $sum = ($w | Measure-Object -Sum).Sum
      $cursor = $za
      for ($m = 0; $m -lt $n; $m++) {
        $zs = $cursor; $ze = $cursor + ($w[$m] / $sum); $cursor = $ze
        if ($rnd.NextDouble() -lt 0.06) { continue }                   # hueco
        $hFrac = 0.60 + 0.34 * $rnd.NextDouble()
        $fBook = $fShelf - ($fShelf - ($fTopLevel + $lvl * 0.06)) * $hFrac
        $zm = ($zs + $ze) / 2.0
        $depth = [math]::Pow($zm / $zMax, 0.85)
        $height = 1.0 - (($fBook + $fShelf) / 2.0)                     # más alto → más oscuro (cerca del techo)
        $a = 0.10 + 0.70 * $depth + 0.28 * $height
        $a = [math]::Min(0.93, [math]::Max(0.06, $a)); $a = [math]::Round($a * 12) / 12.0
        $base = $palette[$rnd.Next($palette.Length)]
        $col = Mix $base $fog $a
        AddQuad $col @((PX $side $zs),(PY $fBook $zs),(PX $side $ze),(PY $fBook $ze),(PX $side $ze),(PY $fShelf $ze),(PX $side $zs),(PY $fShelf $zs))
      }
    }
  }
}

# ── Suelo, alfombra, techo, luces ──────────────────────────
$yFloorFar = PY 1.0 $zMax
$yTopFar = PY 0.0 $zMax
$xLFar = PX -1 $zMax; $xRFar = PX 1 $zMax
$floor = ""
$sx0 = S 0; $sxN = S $zMax
$carpetW = 230.0
function CarpetPts([double]$hw, [double]$z0, [double]$z1) {
  "{0},{1} {2},{3} {4},{5} {6},{7}" -f ([int]($VPx - $hw * (S $z0))),(PY 1.0 $z0),([int]($VPx - $hw * (S $z1))),(PY 1.0 $z1),([int]($VPx + $hw * (S $z1))),(PY 1.0 $z1),([int]($VPx + $hw * (S $z0))),(PY 1.0 $z0)
}
$carpet = CarpetPts $carpetW 0 $zMax
$carpetBorder = CarpetPts ($carpetW * 0.84) 0 $zMax
$carpetIn = CarpetPts ($carpetW * 0.70) 0 $zMax

# Líneas del parqué (de cada z) y vigas del techo
$planks = New-Object System.Text.StringBuilder
for ($z = 0; $z -le $Slices; $z++) { $y = PY 1.0 $z; [void]$planks.Append(("M0 {0}H{1}" -f $y, $VW)) }
foreach ($fx in -1100,-760,-470,-230,230,470,760,1100) { [void]$planks.Append(("M{0} {1}L{2} {3}" -f ([int]($VPx + $fx * 1.0)), $VH, $VPx, $VPy)) }
$beams = New-Object System.Text.StringBuilder
for ($z = 0; $z -le $Slices; $z++) {
  $t = [math]::Max(4, 38 * (S $z)); $yT = PY 0.0 $z
  $xl = PX -1 $z; $xr = PX 1 $z
  [void]$beams.Append(("M{0} {1}H{2}V{3}H{0}Z" -f $xl, ($yT - [int]$t), $xr, ($yT + [int]($t * 0.2))))
}
$lamps = New-Object System.Text.StringBuilder
for ($z = 1; $z -le $Slices; $z += 2) {
  $s = S $z; $cx = $VPx; $cy = [int]($VPy - 470 * $s); $r = [math]::Max(3, [int](30 * $s)); $top = PY 0.0 $z
  [void]$lamps.Append(("<path d=`"M{0} {1}V{2}`" stroke=`"#1a0d07`" stroke-width=`"{3}`"/>" -f $cx, $top, $cy, [math]::Max(1,[int](3*$s))))
  [void]$lamps.Append(("<circle cx=`"{0}`" cy=`"{1}`" r=`"{2}`" fill=`"url(#halo)`"/>" -f $cx, $cy, ($r * 6)))
  [void]$lamps.Append(("<circle cx=`"{0}`" cy=`"{1}`" r=`"{2}`" fill=`"#ffe9b0`"/>" -f $cx, $cy, $r))
}
# Lectora o lector (escala humana) sobre la alfombra
$pz = 7.5; $ps = S $pz; $pxc = $VPx + 40 * $ps; $pyBase = PY 1.0 $pz; $ph = 175 * $ps
$person = ("<g fill=`"#150a06`"><ellipse cx=`"{0}`" cy=`"{1}`" rx=`"{2}`" ry=`"{3}`"/><path d=`"M{4} {5}q{6} {7} {8} 0v{9}h-{8}z`"/></g>" -f
  [int]$pxc, [int]($pyBase - $ph + 12*$ps), [int](11*$ps), [int](13*$ps),
  [int]($pxc - 21*$ps), [int]($pyBase - $ph*0.70), 0, 0, [int](42*$ps), [int]($ph*0.70))
# Ventana ojival del fondo
$wcx = $VPx; $wHalf = [int](120 * $sxN * 1.0 * 1.0); 
$wTop = [int]($VPy - 215 * $sxN); $wBot = [int]($VPy + 70 * $sxN); $ww = [int](95 * $sxN * 1.0)

$sb = New-Object System.Text.StringBuilder
[void]$sb.Append(@"
<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 $VW $VH" preserveAspectRatio="xMidYMid slice" role="img" aria-label="Una inmensa biblioteca con estanterías hasta el techo y una alfombra burdeos que lleva a una ventana iluminada">
<defs>
  <radialGradient id="glow" cx="50%" cy="50%" r="50%"><stop offset="0" stop-color="#fff2c8" stop-opacity=".95"/><stop offset=".35" stop-color="#f3b660" stop-opacity=".55"/><stop offset="1" stop-color="#d9722b" stop-opacity="0"/></radialGradient>
  <radialGradient id="halo" cx="50%" cy="50%" r="50%"><stop offset="0" stop-color="#ffd98a" stop-opacity=".5"/><stop offset="1" stop-color="#e0a43a" stop-opacity="0"/></radialGradient>
  <linearGradient id="win" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#fff8dc"/><stop offset=".6" stop-color="#f6c86a"/><stop offset="1" stop-color="#d9722b"/></linearGradient>
  <linearGradient id="fl" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#3a2013"/><stop offset="1" stop-color="#1a0d07"/></linearGradient>
  <linearGradient id="ceil" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#120804"/><stop offset="1" stop-color="#2b1810"/></linearGradient>
  <linearGradient id="shaft" x1="0" y1="0" x2="0" y2="1"><stop offset="0" stop-color="#ffe9b0" stop-opacity=".30"/><stop offset="1" stop-color="#ffe9b0" stop-opacity="0"/></linearGradient>
</defs>
<rect width="$VW" height="$VH" fill="#241109"/>
<rect width="$VW" height="$yTopFar" fill="url(#ceil)"/>
<rect x="$xLFar" y="$yTopFar" width="$($xRFar-$xLFar)" height="$($yFloorFar-$yTopFar)" fill="#2b1810"/>
<path d="M$($wcx-$ww) $wBot V$($wTop+$ww) A$ww $ww 0 0 1 $($wcx+$ww) $($wTop+$ww) V$wBot Z" fill="url(#win)"/>
<path d="M$wcx $wTop V$wBot M$($wcx-$ww) $($wTop+$ww*2) H$($wcx+$ww)" stroke="#7a4a2a" stroke-width="$([math]::Max(1,[int](3*$sxN*2)))" fill="none"/>
<polygon points="$($wcx-$ww),$wBot $($wcx+$ww),$wBot 1150,$VH 450,$VH" fill="url(#shaft)"/>
<rect y="$yFloorFar" width="$VW" height="$($VH-$yFloorFar)" fill="url(#fl)"/>
<path d="$($planks.ToString())" stroke="#0f0703" stroke-opacity=".55" stroke-width="2" fill="none"/>
<polygon points="$carpet" fill="#4a1519"/>
<polygon points="$carpetBorder" fill="#6e1f23"/>
<polygon points="$carpetIn" fill="#8b2a2f" fill-opacity=".85"/>
"@)
foreach ($k in $paths.Keys) { [void]$sb.Append(("<path fill=`"{0}`" d=`"{1}`"/>`n" -f $k, $paths[$k].ToString())) }
[void]$sb.Append(("<path fill=`"#1c0e07`" d=`"{0}`"/>`n" -f $boards.ToString()))
[void]$sb.Append(("<path fill=`"#150a06`" d=`"{0}`"/>`n" -f $beams.ToString()))
[void]$sb.Append("<ellipse cx=`"$VPx`" cy=`"$($VPy+10)`" rx=`"330`" ry=`"260`" fill=`"url(#glow)`" opacity=`".55`"/>`n")
[void]$sb.Append($lamps.ToString()); [void]$sb.Append("`n"); [void]$sb.Append($person)
[void]$sb.Append("`n</svg>`n")
[System.IO.File]::WriteAllText($Out, $sb.ToString(), (New-Object System.Text.UTF8Encoding($false)))
$len = (Get-Item $Out).Length
"Generado {0} ({1:N0} KB, {2} colores de lomo)" -f (Resolve-Path $Out), ($len/1KB), $paths.Count
