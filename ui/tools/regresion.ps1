<#
.SYNOPSIS
  Regresión visual y de reflujo: desbordamiento horizontal y comparación de capturas por pantalla y ancho.
.DESCRIPTION
  1) Desbordamiento: mide, para cada pantalla y ancho (320, 390, 768, 1280), si el contenido es más ancho que la ventana.
  2) Capturas: guarda una captura por pantalla y ancho y las compara con la línea base (si existe).
  Las animaciones se desactivan para que las capturas sean deterministas. Los datos de la demo cambian con el tiempo
  («hace 3 horas», fechas relativas), por eso se tolera un pequeño porcentaje de píxeles distintos (-Umbral).
.PARAMETER Actualizar         Guarda las capturas actuales como nueva línea base.
.PARAMETER SoloDesbordamiento Omite las capturas (rápido: ~1 min).
.PARAMETER Anchos             Anchos a probar. Por defecto 320, 390, 768, 1280.
.PARAMETER Umbral             % máximo de píxeles distintos antes de marcar la pantalla (por defecto 1.5).
.PARAMETER Base               Carpeta de la línea base (por defecto docs\v5\baseline).
  Uso:  powershell -ExecutionPolicy Bypass -File ui\tools\regresion.ps1 [-Actualizar] [-SoloDesbordamiento]
#>
param([switch]$Actualizar, [switch]$SoloDesbordamiento, [int[]]$Anchos = @(320, 390, 768, 1280), [double]$Umbral = 1.5, [string]$Base)
. "$PSScriptRoot\_comun.ps1"
Add-Type -AssemblyName System.Drawing

$raiz = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
if (-not $Base) { $Base = Join-Path $raiz 'docs\v5\baseline' }
$dir = New-Trabajo 'regresion'
$actual = Join-Path $dir 'actual'; New-Item -ItemType Directory $actual | Out-Null
$sesion = Connect-Demo

# Congela animaciones y avisa del ancho real del documento
$congelar = '<style>*,*::before,*::after{animation:none!important;transition:none!important;scroll-behavior:auto!important}</style>'
$medir = '<script>window.addEventListener("DOMContentLoaded",function(){setTimeout(function(){var d=document.documentElement;parent.postMessage({sw:d.scrollWidth,iw:innerWidth},"*")},2200)})</script>'
Save-Paginas $sesion $dir ($congelar + $medir)
$nombres = @(Get-Paginas | ForEach-Object { $_.n })

# ───────── 1. Desbordamiento horizontal ─────────
Write-Host "1/2 Desbordamiento horizontal ($($nombres.Count) pantallas x $($Anchos -join '/') px)"
$desborda = New-Object Collections.Generic.List[string]
$medidas = 0
foreach ($w in $Anchos) {
    $js = ($nombres | ForEach-Object { "`"$_`"" }) -join ','
    $envol = @"
<body><pre id="o"></pre><iframe id="f" style="width:${w}px;height:900px;border:0"></iframe><script>
var names=[$js],i=0,out=document.getElementById("o"),f=document.getElementById("f"),timer;
function next(){if(i>=names.length){out.textContent+="FIN";return}f.src=names[i]+".html";timer=setTimeout(function(){out.textContent+="TIMEOUT|"+names[i]+"|$w\n";i++;next()},8000)}
addEventListener("message",function(e){clearTimeout(timer);out.textContent+="M|"+names[i]+"|$w|"+e.data.sw+"|"+e.data.iw+"\n";i++;next()});next();
</script></body>
"@
    $arch = Join-Path $dir "medir-$w.html"
    [IO.File]::WriteAllText($arch, $envol, (New-Object Text.UTF8Encoding($false)))
    $res = Get-DomPre (ConvertTo-FileUrl $arch) 240000
    foreach ($l in ($res -split "`n")) {
        $c = $l.Trim() -split '\|'
        if ($c[0] -eq 'M') { $medidas++; if ([int]$c[3] -gt [int]$c[4] + 1) { $desborda.Add("$($c[1]) a $($c[2]) px (contenido $($c[3]) > ventana $($c[4]))") } }
        elseif ($c[0] -eq 'TIMEOUT') { $desborda.Add("SIN MEDIDA: $($c[1]) a $($c[2]) px") }
    }
}
Write-Host "   medidas: $medidas / $($nombres.Count * $Anchos.Count)"
if ($desborda.Count) { $desborda | ForEach-Object { Write-Host "   ✗ $_" -ForegroundColor Red } } else { Write-Host '   Sin desbordamiento horizontal.' -ForegroundColor Green }
$fallo = ($desborda.Count -gt 0) -or ($medidas -ne $nombres.Count * $Anchos.Count)

# ───────── 2. Capturas y comparación ─────────
if (-not $SoloDesbordamiento) {
    Write-Host '2/2 Capturas'
    $trabajos = foreach ($w in $Anchos) {
        Start-Job -ArgumentList $PSScriptRoot, $dir, $actual, $w, $nombres -ScriptBlock {
            param($tools, $dir, $actual, $w, $nombres)
            . "$tools\_comun.ps1"
            foreach ($n in $nombres) {
                $envol = Join-Path $dir "marco-$n-$w.html"
                [IO.File]::WriteAllText($envol, "<body style=`"margin:0`"><iframe src=`"$n.html`" style=`"width:${w}px;height:900px;border:0;display:block`"></iframe></body>", (New-Object Text.UTF8Encoding($false)))
                $null = Save-Captura (ConvertTo-FileUrl $envol) (Join-Path $actual "$n-$w.png") ([Math]::Max($w, 500)) 900 4500
            }
        }
    }
    $null = $trabajos | Wait-Job; $trabajos | Remove-Job
    $hechas = @(Get-ChildItem $actual -Filter *.png).Count
    Write-Host "   capturas: $hechas / $($nombres.Count * $Anchos.Count)"
    if ($hechas -ne $nombres.Count * $Anchos.Count) { $fallo = $true }

    if ($Actualizar) {
        New-Item -ItemType Directory $Base -Force | Out-Null
        Copy-Item (Join-Path $actual '*.png') $Base -Force
        Write-Host "   Línea base actualizada en $Base" -ForegroundColor Green
    }
    elseif (-not (Test-Path $Base)) { Write-Host "   No hay línea base en $Base (usa -Actualizar para crearla)." -ForegroundColor Yellow }
    else {
        $dif = New-Object Collections.Generic.List[string]; $comparadas = 0
        foreach ($f in Get-ChildItem $actual -Filter *.png) {
            $b = Join-Path $Base $f.Name
            if (-not (Test-Path $b)) { $dif.Add("$($f.Name): sin línea base"); continue }
            $a1 = [Drawing.Bitmap]::FromFile($f.FullName); $b1 = [Drawing.Bitmap]::FromFile($b)
            try {
                $comparadas++
                if ($a1.Width -ne $b1.Width -or $a1.Height -ne $b1.Height) { $dif.Add("$($f.Name): tamaño distinto ($($a1.Width)x$($a1.Height) vs $($b1.Width)x$($b1.Height))"); continue }
                $distintos = 0; $total = 0
                for ($y = 0; $y -lt $a1.Height; $y += 3) { for ($x = 0; $x -lt $a1.Width; $x += 3) {
                    $p = $a1.GetPixel($x, $y); $q = $b1.GetPixel($x, $y); $total++
                    if ([Math]::Abs($p.R - $q.R) + [Math]::Abs($p.G - $q.G) + [Math]::Abs($p.B - $q.B) -gt 48) { $distintos++ }
                } }
                $pct = [Math]::Round(100.0 * $distintos / $total, 2)
                if ($pct -gt $Umbral) { $dif.Add("$($f.Name): $pct % de píxeles distintos") }
            } finally { $a1.Dispose(); $b1.Dispose() }
        }
        Write-Host "   comparadas: $comparadas"
        if ($dif.Count) { $dif | ForEach-Object { Write-Host "   ✗ $_" -ForegroundColor Red }; $fallo = $true }
        else { Write-Host "   Sin diferencias por encima del $Umbral %." -ForegroundColor Green }
        Write-Host "   Capturas actuales: $actual"
    }
}
if ($fallo) { exit 1 }
