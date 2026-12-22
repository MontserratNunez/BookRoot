<#
.SYNOPSIS  Revisión de contraste (WCAG 2.2) de las combinaciones de color de docs/desing.md.
.DESCRIPTION Lee los tokens de tokens.css y calcula la razón de contraste de cada par. Texto normal ≥ 4.5; texto grande y componentes ≥ 3.
  Uso: powershell -ExecutionPolicy Bypass -File ui\tools\contraste.ps1   (código de salida 1 si algún par exigido no cumple)
#>
$css = Get-Content (Join-Path $PSScriptRoot '..\..\BookDiary\wwwroot\css\tokens.css') -Raw
function Token($n) { if ($css -match "--$([regex]::Escape($n)):\s*(#[0-9a-fA-F]{6})") { return $Matches[1] } throw "Token --$n no encontrado" }
function Rgb($h) { @([Convert]::ToInt32($h.Substring(1, 2), 16), [Convert]::ToInt32($h.Substring(3, 2), 16), [Convert]::ToInt32($h.Substring(5, 2), 16)) }
function Lum($c) { $v = $c | ForEach-Object { $x = $_ / 255; if ($x -le 0.03928) { $x / 12.92 } else { [Math]::Pow(($x + 0.055) / 1.055, 2.4) } }; 0.2126 * $v[0] + 0.7152 * $v[1] + 0.0722 * $v[2] }
function Ratio($a, $b) { $l1 = Lum $a; $l2 = Lum $b; if ($l1 -lt $l2) { $t = $l1; $l1 = $l2; $l2 = $t }; ($l1 + 0.05) / ($l2 + 0.05) }
function Mezcla($fg, $bg, $alfa) { @(0, 1, 2 | ForEach-Object { [int][Math]::Round($fg[$_] * $alfa + $bg[$_] * (1 - $alfa)) }) }

$pares = @(
  @('ink', 'paper', 4.5, 'Texto principal sobre fondo de página'),
  @('ink', 'cream', 4.5, 'Texto principal sobre tarjetas'),
  @('ink', 'paper-2', 4.5, 'Texto principal sobre secciones alternas'),
  @('ink-soft', 'paper', 4.5, 'Texto secundario sobre página'),
  @('ink-soft', 'cream', 4.5, 'Texto secundario sobre tarjetas'),
  @('ink-soft', 'paper-2', 4.5, 'Texto secundario sobre secciones alternas'),
  @('burgundy', 'paper', 4.5, 'Enlaces sobre página'),
  @('burgundy', 'cream', 4.5, 'Enlaces sobre tarjetas'),
  @('cream', 'burgundy', 4.5, 'Botón principal'),
  @('cream', 'burgundy-deep', 4.5, 'Botón principal (hover) y pie oscuro'),
  @('rust', 'paper', 4.5, 'Eyebrow y acentos de texto sobre página'),
  @('rust', 'cream', 4.5, 'Eyebrow y estrellas sobre tarjetas'),
  @('rust', 'paper-2', 3.0, 'Acentos sobre secciones alternas: SOLO texto grande (≥ 24 px o 19 px negrita) o decorativo'),
  @('cream', 'rust', 4.5, 'Texto sobre fondo óxido'),
  @('danger', 'cream', 4.5, 'Errores sobre tarjetas'),
  @('danger', 'paper', 4.5, 'Errores sobre página'),
  @('cream', 'danger', 4.5, 'Botón de peligro'),
  @('moss', 'cream', 4.5, 'Estado correcto sobre tarjetas'),
  @('burgundy-deep', 'ochre', 4.5, 'Número de día y posición (círculo ocre)'),
  @('ink', 'ochre', 4.5, 'Etiquetas sobre ocre'),
  @('cream', 'moss', 4.5, 'Texto sobre verde musgo'),
  @('rust', 'cream', 3.0, 'Estrellas (componente gráfico, 3:1)'),
  @('burgundy', 'cream', 3.0, 'Contorno de botones y foco (3:1)')
)
$fallos = 0
Write-Host ('{0,-14} {1,-14} {2,7} {3,6}  {4}' -f 'Texto/figura', 'Fondo', 'Razón', 'Mín.', 'Uso')
foreach ($p in $pares) {
    $r = Ratio (Rgb (Token $p[0])) (Rgb (Token $p[1]))
    $ok = $r -ge $p[2]; if (-not $ok) { $fallos++ }
    Write-Host ('{0,-14} {1,-14} {2,7:N2} {3,6}  {4}  {5}' -f $p[0], $p[1], $r, $p[2], $p[3], $(if ($ok) { '✓' } else { '✗' })) -ForegroundColor $(if ($ok) { 'Gray' } else { 'Red' })
}
# Borde de campos: rgba(43,24,16,.55) sobre #fff9ec (≥ 3:1, WCAG 1.4.11)
$borde = Mezcla (Rgb (Token 'ink')) (Rgb '#fff9ec') 0.55
$rb = Ratio $borde (Rgb '#fff9ec')
Write-Host ('{0,-14} {1,-14} {2,7:N2} {3,6}  Borde de campos de formulario  {4}' -f 'borde campo', 'campo', $rb, 3.0, $(if ($rb -ge 3) { '✓' } else { '✗' }))
if ($rb -lt 3) { $fallos++ }
if ($fallos) { Write-Host "$fallos combinaciones no cumplen." -ForegroundColor Red; exit 1 } else { Write-Host 'Todas las combinaciones cumplen.' -ForegroundColor Green }
