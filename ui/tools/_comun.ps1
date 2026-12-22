# BookRoot · utilidades compartidas por las herramientas de calidad visual (V5).
# Requisitos: Windows + Microsoft Edge + la demo en marcha (docker compose -f docker-compose.demo.yml up -d).
# Se carga con:  . "$PSScriptRoot\_comun.ps1"

$ErrorActionPreference = 'Stop'
[Net.ServicePointManager]::SecurityProtocol = [Net.SecurityProtocolType]::Tls12
# Solo para la demo local (certificado de desarrollo): se acepta únicamente localhost.
if (-not ('BookRootCert' -as [type])) {
    Add-Type -TypeDefinition 'using System.Net; using System.Net.Security; using System.Security.Cryptography.X509Certificates; public static class BookRootCert { public static bool Local(object s, X509Certificate c, X509Chain ch, SslPolicyErrors e) { var r = s as HttpWebRequest; return r != null && (r.RequestUri.Host == "localhost" || r.RequestUri.Host == "127.0.0.1"); } public static void Allow() { ServicePointManager.ServerCertificateValidationCallback = new RemoteCertificateValidationCallback(Local); } }'
}
[BookRootCert]::Allow()

$script:Base = 'https://localhost:8444'
$script:EmailDemo = 'demo@bookroot.test'
$script:ClaveDemo = 'Demo1234!'      # datos públicos de la demo (docker-compose.demo.yml); no son de producción

function Get-EdgePath {
    foreach ($p in "${env:ProgramFiles(x86)}\Microsoft\Edge\Application\msedge.exe", "$env:ProgramFiles\Microsoft\Edge\Application\msedge.exe") { if (Test-Path $p) { return $p } }
    throw 'No se encontró Microsoft Edge.'
}

function New-Trabajo([string]$nombre) {
    $d = Join-Path ([IO.Path]::GetTempPath()) "bookroot-$nombre"
    if (Test-Path $d) { Remove-Item $d -Recurse -Force }
    New-Item -ItemType Directory $d | Out-Null
    return $d
}

function ConvertTo-FileUrl([string]$ruta) { 'file:///' + ((Resolve-Path $ruta).Path -replace '\\', '/') }

# Páginas que se auditan. accion = JS que deja abierto un diálogo o cambia de pestaña antes de medir.
function Get-Paginas {
    @(
        @{ n = 'landing';           p = '/';                                  anon = $true }
        @{ n = 'login';             p = '/Authentication/Login';              anon = $true }
        @{ n = 'registro';          p = '/Authentication/SignUp';             anon = $true }
        @{ n = 'recuperar';         p = '/Authentication/ForgotPassword';     anon = $true }
        @{ n = 'inicio';            p = '/Home' }
        @{ n = 'diario';            p = '/Journal' }
        @{ n = 'diario-exportar';   p = '/Journal';                           accion = "document.getElementById('exportModal').showModal()" }
        @{ n = 'libros';            p = '/Books' }
        @{ n = 'libros-editar';     p = '/Books';                             accion = "document.querySelector('.btn-editar').click()" }
        @{ n = 'libros-pendientes'; p = '/Books';                             accion = "document.getElementById('reading-tab').click()" }
        @{ n = 'listas';            p = '/Lists' }
        @{ n = 'lista';             p = '{LISTA}' }
        @{ n = 'crear-lista';       p = '/List/Create' }
        @{ n = 'busqueda';          p = '/Book/Search?q=or' }
        @{ n = 'busqueda-usuarios'; p = '/User/Search?q=a' }
        @{ n = 'libro';             p = '/Book/Details?bookWorkKey=DEMO006W' }
        @{ n = 'libro-leido';       p = '/Book/Details?bookWorkKey=DEMO006W';  accion = "document.querySelector('.js-open-modal-completado').click()" }
        @{ n = 'libro-listas';      p = '/Book/Details?bookWorkKey=DEMO006W';  accion = "document.querySelector('.js-open-modal-listas').click()" }
        @{ n = 'libro-favoritos';   p = '/Book/Details?bookWorkKey=DEMO017W';  accion = "document.querySelector('.js-open-modal-quitar-favorito').click()" }
        @{ n = 'perfil';            p = '/User/Profile' }
        @{ n = 'perfil-ajeno';      p = '/User/Profile/ana' }
        @{ n = 'top4';              p = '/User/EditTopFour' }
        @{ n = 'top4-confirmar';    p = '/User/EditTopFour';                  accion = "document.querySelector('.js-ask-delete').click()" }
        @{ n = 'avatar';            p = '/User/EditProfileImage' }
        @{ n = 'editar-perfil';     p = '/User/Edit' }
        @{ n = 'config';            p = '/User/Config' }
        @{ n = 'config-eliminar';   p = '/User/Config';                       accion = "document.getElementById('DeleteProfile').click()" }
        @{ n = 'contrasena';        p = '/User/ChangePassword' }
        @{ n = 'privacidad';        p = '/Privacy';                           anon = $true }
        @{ n = 'terminos';          p = '/Terms';                             anon = $true }
        @{ n = 'atribuciones';      p = '/Attributions';                      anon = $true }
        @{ n = 'error404';          p = '/ruta-que-no-existe' }
    )
}

function Connect-Demo {
    # Devuelve una sesión web con la usuaria demo autenticada.
    try { $null = Invoke-WebRequest "$script:Base/" -UseBasicParsing -TimeoutSec 10 }
    catch { throw "La demo no responde en $script:Base. Arráncala con: docker compose -f docker-compose.demo.yml up -d" }
    $r = Invoke-WebRequest "$script:Base/Authentication/Login" -UseBasicParsing -SessionVariable sesion
    if ($r.Content -notmatch '__RequestVerificationToken"[^>]*value="([^"]+)"') { throw 'No se encontró el token antifalsificación del login.' }
    $cuerpo = @{ '__RequestVerificationToken' = $Matches[1]; Email = $script:EmailDemo; Password = $script:ClaveDemo }
    $null = Invoke-WebRequest "$script:Base/Authentication/Login" -Method Post -Body $cuerpo -WebSession $sesion -UseBasicParsing -MaximumRedirection 5
    $inicio = Invoke-WebRequest "$script:Base/Home" -WebSession $sesion -UseBasicParsing
    if ($inicio.Content -notmatch 'appbar') { throw 'No se pudo iniciar sesión con la usuaria de la demo (¿cambió la clave?).' }
    return $sesion
}

function Get-Html($sesion, [string]$ruta, [bool]$anon) {
    $p = @{ Uri = "$script:Base$ruta"; UseBasicParsing = $true }
    if (-not $anon) { $p.WebSession = $sesion }
    try { (Invoke-WebRequest @p).Content } catch { $resp = $_.Exception.Response; if ($resp) { (New-Object IO.StreamReader($resp.GetResponseStream())).ReadToEnd() } else { throw } }
}

function Get-Json($sesion, [string]$ruta) { (Invoke-WebRequest "$script:Base$ruta" -WebSession $sesion -UseBasicParsing).Content }

# Guarda cada página como archivo local (con <base> hacia la demo) y simula las llamadas fetch con datos reales de la demo.
function Save-Paginas($sesion, [string]$dir, [string]$inyeccion) {
    $lista = [regex]::Match((Get-Html $sesion '/Lists' $false), '/Lists/Details/[^"]+').Value
    $top = Get-Json $sesion '/User/GetTopFourJson?username=demo'
    $logros = Get-Json $sesion '/User/GetAchievementsJson?username=demo'
    $listas = Get-Json $sesion '/List/GetMyListsJson?bookWorkKey=DEMO006W'
    $mock = "window.fetch=function(u){u=String(u);var d=u.indexOf('TopFour')>=0?${top}:(u.indexOf('Achievements')>=0?${logros}:(u.indexOf('GetMyLists')>=0?${listas}:[]));return Promise.resolve({ok:true,json:function(){return Promise.resolve(d)},text:function(){return Promise.resolve('')}})};"
    foreach ($pg in Get-Paginas) {
        $ruta = $pg.p -replace '\{LISTA\}', $lista
        $html = Get-Html $sesion $ruta ([bool]$pg.anon)
        $cabeza = "<base href=`"$script:Base/`"><script>$mock</script>$inyeccion"
        $html = $html.Replace('<head>', "<head>$cabeza")
        if ($pg.accion) {
            $act = "<script>document.addEventListener('DOMContentLoaded',function(){setTimeout(function(){try{$($pg.accion)}catch(e){}},1200)})</script>"
            $html = $html.Replace('</body>', "$act</body>")
        }
        [IO.File]::WriteAllText((Join-Path $dir "$($pg.n).html"), $html, (New-Object Text.UTF8Encoding($false)))
    }
}

function Stop-EdgePerfil([string]$perfil) {
    Get-CimInstance Win32_Process -Filter "Name='msedge.exe'" | Where-Object { $_.CommandLine -like "*$perfil*" } | ForEach-Object { Stop-Process -Id $_.ProcessId -Force -ErrorAction SilentlyContinue }
}

function Invoke-Edge([string[]]$extra, [string]$url, [string]$salida, [int]$limiteSeg = 150) {
    $perfil = Join-Path ([IO.Path]::GetTempPath()) ("bookroot-edge-" + [guid]::NewGuid().ToString('N').Substring(0, 8))
    $a = @('--headless', '--no-sandbox', '--disable-gpu', '--ignore-certificate-errors', '--allow-file-access-from-files', "--user-data-dir=$perfil") + $extra + @($url)
    $ps = @{ FilePath = (Get-EdgePath); ArgumentList = $a; PassThru = $true; WindowStyle = 'Hidden' }
    $ps.RedirectStandardError = (Join-Path ([IO.Path]::GetTempPath()) "bookroot-edge-err.txt")   # el ruido de Edge no es interesante
    if ($salida) { $ps.RedirectStandardOutput = $salida }
    $p = Start-Process @ps
    if (-not $p.WaitForExit($limiteSeg * 1000)) { try { $p.Kill() } catch { } }
    Stop-EdgePerfil $perfil
    Start-Sleep -Milliseconds 300
    if (Test-Path $perfil) { Remove-Item $perfil -Recurse -Force -ErrorAction SilentlyContinue }
}

function Get-DomPre([string]$url, [int]$budget = 90000) {
    $tmp = Join-Path ([IO.Path]::GetTempPath()) ("dump-" + [guid]::NewGuid().ToString('N') + '.txt')
    Invoke-Edge @("--virtual-time-budget=$budget", '--dump-dom') $url $tmp
    $txt = if (Test-Path $tmp) { Get-Content $tmp -Raw -Encoding UTF8 } else { '' }
    Remove-Item $tmp -Force -ErrorAction SilentlyContinue
    if ($txt -match '(?s)<pre id="o"[^>]*>(.*?)</pre>') { return [Net.WebUtility]::HtmlDecode($Matches[1]) }
    return ''
}

function Save-Captura([string]$url, [string]$png, [int]$ancho, [int]$alto, [int]$budget = 4000) {
    if (Test-Path $png) { Remove-Item $png -Force }
    Invoke-Edge @("--virtual-time-budget=$budget", "--window-size=$ancho,$alto", "--screenshot=$png") $url $null 90
    return (Test-Path $png)
}
