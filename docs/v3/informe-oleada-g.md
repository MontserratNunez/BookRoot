# Oleada G · Privacidad, Términos, Atribuciones, Error y 404

Alcance: **solo visual**. El texto de las páginas legales no se ha tocado: se cambiaron únicamente clases y marcado.

| Vista | Cambios |
|---|---|
| `Public/Privacy`, `Public/Terms` | Se sustituyen las clases de Bootstrap/estilos en línea por `.legal*`; los 10–11 artículos conservan numeración y contenido. Correo de contacto (revelado por JS) con estilo `.legal__mail`. |
| `Public/Attributions` | Tarjetas `.credit` en rejilla, iconos del sprite, enlaces externos con `rel="noopener noreferrer"` intactos. |
| `Shared/Error`, `Shared/NotFound` | Componente `.errorpage` (código grande, título, texto, acciones). Misma lógica del botón «Regresar». |

Cambios técnicos: la cabecera de cada página legal usa `h1` más pequeño (los títulos legales son largos y en mayúsculas) con `text-wrap: balance`.

## Verificación
- `/Privacy`, `/Terms`, `/Attributions`, `/ruta-x` (404), `/Error/500` y `/` con y sin sesión → códigos esperados; `fail:` en logs = 0.
- Capturas en `docs/v3/capturas-oleada-g/` (escritorio y móvil).
- No verificado: la revelación del correo por JS en un navegador real (solo se comprobó que el marcado y el script se conservan).

## Estado de la V3
Todas las oleadas (A–G) migradas. Pendiente antes de cerrar la fase: retirada de alias y capas heredadas (ver `plan-desing.md`).
