# Guía de contribución visual

Una página para quien añada o cambie pantallas de BookRoot. La referencia completa es [`desing.md`](desing.md); los ejemplos vivos, [`ui/componentes.html`](../ui/componentes.html).

## Antes de empezar
1. ¿Ya existe un componente? Búscalo en `desing.md` §14 y §16–§22 (botones, tarjetas, filas, diálogos, estados…).
2. Usa **solo tokens** (`var(--burgundy)`, `var(--ink)`, `var(--ease)`…). Los colores nuevos exigen comprobar el contraste (`ui\tools\contraste.ps1`).
3. Escribe el HTML con los **Tag Helpers** (`<br-cover>`, `<br-stars>`, `<br-avatar>`, `<br-alert>`, `<br-empty>`) y los iconos del sprite (`<svg class="icon"><use href="#i-…">`).

## Qué usar / qué evitar
| Usa | Evita |
|---|---|
| `.btn` + `btn-primary` / `btn-outline-primary` / `btn-soft` / `btn-danger` | Botones con `style=` o colores propios |
| `.card`, `.block`, `.page__head`, `.form-actions`, `.field` | Bloques `<style>` dentro de la vista |
| `<dialog class="dlg">` (+ `data-dialog-open` / `data-dialog-close`) | Modales hechos con `display:none; position:fixed` |
| `<form data-confirm="…">` para acciones destructivas | `confirm()` del navegador o borrar sin confirmar |
| `<br-empty>` con **texto y una acción** | Cajas vacías sin siguiente paso |
| `BR.skeleton.*`, `BR.errorState`, `BR.emptyState` para datos cargados por JS | Textos sueltos «Cargando…» / «Error» |
| `BR.celebrate()` solo para primer libro leído y logros | Hojas o confeti en otros sitios |
| Movimiento con `--ease` y `--t-fast/med/slow` | Animaciones sin `prefers-reduced-motion` |
| `rem` y `html{font-size:100%}` | Tamaños de letra en `px` para texto |
| Texto de enlace descriptivo («Ver lista: Mis favoritos») | «Haz clic aquí» |
| Fuentes del diseño: Fraunces (títulos) + Figtree (texto) | Otras fuentes o CDN nuevas (la CSP las bloqueará) |

## Accesibilidad mínima de cada pantalla
- Un solo `<h1>`; jerarquía sin saltos. Foco visible y orden de tabulación lógico.
- Imagen informativa con `alt`; decorativa con `alt=""` o `aria-hidden`.
- Objetivos táctiles ≥ 24 × 24 px (WCAG 2.2, 2.5.8). Contraste ≥ 4,5:1 en texto.
- Los estados de carga se anuncian (`role="status"`), los errores con `role="alert"` y siempre ofrecen una acción.
- Prueba a 320 px de ancho y con zoom 200 %: nada debe desbordar ni taparse.

## Comprobar antes de entregar (con la demo en marcha)
```powershell
docker compose -f docker-compose.demo.yml up -d --build
powershell -ExecutionPolicy Bypass -File ui\tools\accesibilidad.ps1      # axe-core en 32 pantallas y diálogos
powershell -ExecutionPolicy Bypass -File ui\tools\regresion.ps1          # desbordamiento + comparación con la línea base
powershell -ExecutionPolicy Bypass -File ui\tools\contraste.ps1          # contraste de la paleta
```
> La línea base visual (`docs\v5\baseline`) **todavía no existe**: la primera vez, ejecuta `regresion.ps1 -Actualizar` con la demo en marcha (~15 min). Hasta entonces el script solo mide el desbordamiento (`-SoloDesbordamiento`, ~1 min).

Si el cambio visual es intencionado: `regresion.ps1 -Actualizar` para renovar la línea base, y documenta el componente o variante nuevos en `desing.md`.
Además, recorre la [lista de verificación manual](v5/lista-verificacion.md) (teclado, lector de pantalla, zoom): las herramientas automáticas no la sustituyen.
