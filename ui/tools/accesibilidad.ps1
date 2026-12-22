<#
.SYNOPSIS
  Auditoría de accesibilidad automática (axe-core) sobre las pantallas de la demo, incluidos diálogos abiertos.
.DESCRIPTION
  Reglas: WCAG 2.0/2.1/2.2 A y AA + buenas prácticas de axe. Devuelve código de salida 1 si hay violaciones.
  Requisitos: demo en marcha en https://localhost:8444 y Microsoft Edge. axe-core se descarga una vez a tools/vendor/.
  Uso:  powershell -ExecutionPolicy Bypass -File ui\tools\accesibilidad.ps1
  Nota: axe detecta ~30-40 % de los problemas; no sustituye la lista de verificación manual (docs/v5/lista-verificacion.md).
#>
. "$PSScriptRoot\_comun.ps1"

$axe = Join-Path $PSScriptRoot 'vendor\axe.min.js'
if (-not (Test-Path $axe)) {
    New-Item -ItemType Directory (Split-Path $axe) -Force | Out-Null
    Invoke-WebRequest 'https://cdn.jsdelivr.net/npm/axe-core@4.10.2/axe.min.js' -OutFile $axe -UseBasicParsing
}
$dir = New-Trabajo 'axe'
Copy-Item $axe (Join-Path $dir 'axe.min.js')
$axeUrl = ConvertTo-FileUrl (Join-Path $dir 'axe.min.js')

$sesion = Connect-Demo
$runner = @'
<script>(function(){document.addEventListener("DOMContentLoaded",function(){setTimeout(function(){setTimeout(function(){
try{document.getAnimations().forEach(function(a){try{a.finish()}catch(e){}})}catch(e){}
axe.run(document,{runOnly:{type:"tag",values:["wcag2a","wcag2aa","wcag21a","wcag21aa","wcag22aa","best-practice"]}}).then(function(r){
parent.postMessage({v:r.violations.map(function(v){return{id:v.id,i:v.impact,n:v.nodes.length,t:v.nodes.slice(0,2).map(function(x){return x.target.join(" ")})}})},"*")}).catch(function(e){parent.postMessage({err:String(e)},"*")})},700)},1500)})})();</script>
'@
Save-Paginas $sesion $dir ("<script src=`"$axeUrl`"></script>$runner")

$nombres = (Get-Paginas | ForEach-Object { $_.n })
$total = 0; $informe = New-Object Collections.Generic.List[string]
for ($i = 0; $i -lt $nombres.Count; $i += 8) {
    $grupo = $nombres[$i..([Math]::Min($i + 7, $nombres.Count - 1))]
    $js = ($grupo | ForEach-Object { "`"$_`"" }) -join ','
    $envoltorio = @"
<body><pre id="o"></pre><iframe id="f" style="width:1280px;height:900px;border:0"></iframe><script>
var names=[$js],i=0,out=document.getElementById("o"),f=document.getElementById("f"),timer;
function next(){if(i>=names.length){out.textContent+="FIN";return}f.src=names[i]+".html";timer=setTimeout(function(){out.textContent+="TIMEOUT|"+names[i]+"\n";i++;next()},9000)}
addEventListener("message",function(e){clearTimeout(timer);var d=e.data,n=names[i];if(d.err){out.textContent+="ERR|"+n+"|"+d.err+"\n"}else if(!d.v.length){out.textContent+="OK|"+n+"\n"}else{d.v.forEach(function(v){out.textContent+="VIOLACION|"+n+"|"+v.id+"|"+v.i+"|"+v.n+"|"+v.t.join(" ; ")+"\n"})}i++;next()});next();
</script></body>
"@
    $archivo = Join-Path $dir "grupo-$i.html"
    [IO.File]::WriteAllText($archivo, $envoltorio, (New-Object Text.UTF8Encoding($false)))
    Write-Host "Auditando: $($grupo -join ', ')"
    $res = Get-DomPre (ConvertTo-FileUrl $archivo) 120000
    foreach ($l in ($res -split "`n")) { if ($l.Trim()) { $informe.Add($l.Trim()) } }
}
$ok = ($informe | Where-Object { $_ -like 'OK|*' }).Count
$mal = @($informe | Where-Object { $_ -like 'VIOLACION|*' })
$otros = @($informe | Where-Object { $_ -like 'ERR|*' -or $_ -like 'TIMEOUT|*' })
Write-Host ''; Write-Host "Pantallas sin violaciones: $ok / $($nombres.Count)"
$mal | ForEach-Object { $c = $_ -split '\|'; Write-Host ("  ✗ {0}: {1} ({2}) x{3}  {4}" -f $c[1], $c[2], $c[3], $c[4], $c[5]) -ForegroundColor Red }
$otros | ForEach-Object { Write-Host "  ? $_" -ForegroundColor Yellow }
if ($nombres.Count -eq 0 -or $mal.Count -gt 0 -or $otros.Count -gt 0 -or $ok -ne $nombres.Count) { exit 1 }
Write-Host 'Sin violaciones de axe.' -ForegroundColor Green
