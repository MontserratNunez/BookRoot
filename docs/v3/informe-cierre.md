# Cierre de la V3 · retirada de capas heredadas y regresión

Se hace antes de empezar la V4 para que los estados y microinteracciones se construyan sobre una base limpia.

## 1. Auditoría previa
Búsqueda en `Views/`, `wwwroot/js/` y `TagHelpers/` de: `--br-*`, `btn-br-*`, `cover-style-*`, `br-book-*`, `font-serif`, `text-amber`, `bg-cream`, `bi bi-*`, `site.css`, `bootstrap-icons`. **Resultado: 0 usos reales**, salvo 2 restos en el JS de Privacidad/Términos (`text-amber fw-bold…` → `legal__mail`, corregido).

## 2. Qué se retiró
| Elemento | Antes | Ahora |
|---|---|---|
| `site.css` (320 líneas, tipografías Playfair/DM Sans y componentes del diseño original) | cargado por `_Layout` | **eliminado**. Lo único que aún hacía falta (tamaño base 14 px en móvil / 16 px desde 768 px, `min-height`, `overflow-x`) pasó a `theme.css` |
| Puente `--br-*` (13 variables) en `tokens.css` | presente | **eliminado** |
| Alias `btn-br-*`, `btn-amber`, `cover-style-1…4`, `.br-book-wrapper`, `.br-rating-stars`, `.text-muted-br`, `.font-serif` | en `components.css` / `theme.css` | **eliminados** (selectores `[class*="btn-br-"]` incluidos) |
| Hoja de **Bootstrap Icons** (CDN jsDelivr) | cargada en `_Layout` | **eliminada** (los 36 iconos usados viven en el sprite propio) |
| CSP: `cdn.jsdelivr.net` y `code.jquery.com` | permitidos en `script-src`, `style-src` y `font-src` | **retirados**: la aplicación ya no carga nada de esos orígenes. Seguridad: menos superficie de ataque |
| `ui/componentes.html` | mostraba los alias | secciones de alias eliminadas, sin `site.css` |

Orden de carga actual: `bootstrap → tokens → shell → theme → components` (+ `auth.css` en acceso, `landing.css` en la landing). Fuentes: solo **Fraunces + Figtree**.

## 3. Decisión sobre Bootstrap: se mantiene
Uso real que queda en las vistas: rejilla de utilidades puntual (`mb-4`, `w-100`, `d-block`, `d-none`, `container`), `.form-control`/`.form-select` (rediseñados en `components.css`), `.alert` (a través de `<br-alert>`) y las **pestañas** de «Mis libros» con su JS (`data-bs-toggle`) más el cierre de alertas. Todo está sobrescrito con los tokens. Quitarlo exigiría reescribir pestañas, cierre de alertas, utilidades y revalidar 20+ pantallas **sin ganancia visual**. Se reevalúa en la optimización (peso: `bootstrap.min.css` 160 KB).

## 4. Verificación
- **Rutas**: 14 anónimas y 25 con sesión → 200 (404 donde corresponde); `fail:` en logs = 0; el HTML servido no contiene `site.css`, `bootstrap-icons`, `bi bi-`, `btn-br`, `--br-` ni `cover-style`; `/css/site.css` devuelve 404.
- **CSP** servida: `script-src 'self' 'nonce-…'`; `style-src 'self' 'unsafe-inline' https://fonts.googleapis.com`; `font-src 'self' https://fonts.gstatic.com`. Con esa política las páginas siguen funcionando.
- **Regresión visual** de 21 pantallas × 4 anchos (320, 390, 768 y 1280 px) = **84 capturas, 0 con desbordamiento horizontal** (detector validado con un control positivo). Capturas de referencia de 6 pantallas × 4 anchos en `docs/v3/regresion/` (base para la V5).
- No verificado: lectura visual de las 84 (solo se inspeccionaron algunas) ni el comportamiento con fuentes sin conexión.

## 5. Notas para la V4
- El deslizador «Más leídos» muestra la barra de desplazamiento nativa en móvil (pulir en V4).
- `site.css` fijaba 14 px de base en móvil; se mantuvo para no alterar lo aprobado. Es una decisión de accesibilidad a revisar en la V5 (texto ≥ 16 px).
