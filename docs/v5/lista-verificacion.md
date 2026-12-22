# Lista de verificación de accesibilidad y calidad visual

Marca qué cubre la automatización y qué hay que hacer **a mano** antes de publicar un cambio relevante.
Estado = resultado de la última pasada (V5, 22-dic-2026). ✅ hecho y comprobado · ⬜ pendiente.

| # | Comprobación | Cómo | Estado |
|---|---|---|---|
| 1 | Reglas WCAG 2.0/2.1/2.2 A·AA y buenas prácticas de axe (32 pantallas, incluidos 8 diálogos) | `ui\tools\accesibilidad.ps1` | ✅ 32/32 sin violaciones |
| 2 | Contraste de la paleta (texto ≥ 4,5:1; componentes ≥ 3:1) | `ui\tools\contraste.ps1` | ✅ (rust sobre paper-2 solo para texto grande) |
| 3 | Reflujo a 320 px y sin desbordamiento horizontal (32 pantallas × 4 anchos) | `ui\tools\regresion.ps1 -SoloDesbordamiento` | ✅ 128/128 medidas sin desbordamiento (detector validado con un caso de control) |
| 4 | Regresión visual por pantalla y ancho | `ui\tools\regresion.ps1` (línea base en `docs\v5\baseline`) | ⬜ **pendiente**: la línea base no se llegó a generar (se interrumpió a ~80 de 128 capturas) y la comparación no se ha probado. Crear con `regresion.ps1 -Actualizar` |
| 5 | Tamaño de letra: respeta el ajuste del navegador | `html{font-size:100%}` | ✅ |
| 6 | Objetivos táctiles ≥ 24 px (2.5.8) | axe `target-size` | ✅ (se corrigieron los títulos de «Mis libros») |
| 7 | `prefers-reduced-motion` y pausa de animaciones decorativas | revisión de código + prueba de `BR.celebrate()` con pausa | ✅ (sin probar con el ajuste real del sistema) |
| 8 | **Teclado**: Tab recorre todo en orden lógico, foco siempre visible, Esc cierra diálogos, el foco vuelve al disparador | manual | ⬜ pendiente |
| 9 | **Lector de pantalla** (NVDA/Narrator): títulos, regiones, estados de carga y error anunciados, diálogos con nombre | manual | ⬜ pendiente |
| 10 | **Zoom 200 % y 400 %** en navegador real; texto grande del sistema | manual | ⬜ pendiente (el reflujo a 320 px equivale a 400 % sobre 1280 px y está cubierto por el punto 3) |
| 11 | **Alto contraste de Windows** (`forced-colors`) | manual | ⬜ pendiente |
| 12 | Impresión / PDF del diario exportado | manual | ⬜ pendiente |
| 13 | Páginas servidas con la sesión caducada, errores del servidor (500) y sin conexión | manual | ⬜ pendiente |

Qué **no** detecta axe: orden de lectura con sentido, calidad de los textos alternativos, claridad de los mensajes, trampas de foco sutiles y comportamiento con tecnologías de asistencia reales.
