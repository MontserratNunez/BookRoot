# Fase V4 · Estados, microinteracciones y movimiento

## 1. Qué se hizo
| Área | Entregable |
|---|---|
| **Movimiento** | Tokens `--ease`, `--t-fast/med/slow` (mismas curvas y duraciones que la landing). `prefers-reduced-motion` global en `shell.css`. Pausa del usuario compartida con la landing (`lp-motion` en `localStorage`) y control en el pie de la zona con sesión («Pausar animaciones decorativas»). |
| **Carga** | Esqueletos con la forma real: portadas del Top 4, medallas, filas, listas y huecos de favoritos (`.skeleton--*`, `.skel-*`). Región con `role="status"`, `aria-busy` y texto para lectores de pantalla. En JS: `BR.skeleton.{covers,medals,rows,list,slots,region}`. |
| **Vacío con guía** | Texto + **acción** en todas las pantallas: Inicio («Busca tu primer libro», «Descubre lectores»), Mis libros (completados y pendientes), Diario, Perfil (Top 4 y logros, distinto para propietario y visitante), diálogo de listas («Crear mi primera lista»). En JS: `BR.emptyState`. |
| **Error con salida** | Componente `.errorbox` (icono, título claro, ayuda, «Reintentar»). Sustituye los avisos sueltos del Perfil y de los diálogos de la ficha. En JS: `BR.errorState`. |
| **Microinteracciones** | Botón «enviando» (`.is-loading`, evita dobles envíos, se restaura al volver con «atrás»); estrella valorada que «salta»; alertas con entrada suave; medallas con entrada escalonada; medalla reciente con brillo y etiqueta «¡Nuevo!». |
| **Celebración** | `BR.celebrate()`: hojas de otoño ~4,8 s. Solo en dos puntos: **libro marcado como leído** (el servidor deja `TempData["Celebrate"]`) y **logro nuevo** (propietario, últimos 10 min, una vez por sesión). Respeta la pausa y `prefers-reduced-motion`. |
| **Confirmación de estado** | Marcar como leído / añadir a pendientes desde la ficha ahora muestra mensaje de éxito (antes era silencioso). |
| **Impresión / exportación** | `@media print` en la aplicación y en las 4 exportaciones. **Nuevo diseño «BookRoot (otoño)»** (Fraunces + Figtree, paleta de la marca), ahora por defecto; Floral, Espacio y Manuscrito siguen como opciones. |

## 2. Cambios en servidor (mínimos)
- `InteractionController.Add`: mensaje de éxito + `TempData["Celebrate"]` al completar; mensaje al añadir a pendientes.
- `InteractionController.MarkAsReaded`: `TempData["Celebrate"]`.
- `ExportService` / `JournalController` / `IExportService`: tema por defecto `bookroot`; los temas desconocidos caen en él.
- `_Layout`: `data-celebrate` en `<body>` y script de preferencia de movimiento; `_LayoutAuth` carga `ui.js` (botón «enviando» en los formularios de acceso).

## 3. Accesibilidad
- Las celebraciones duran < 5 s (WCAG 2.2.2) y además se pueden desactivar; no se muestran con «reducir movimiento».
- Estados de carga anunciados (`role="status"`), errores con `role="alert"`, botones con foco y nombre.
- Los esqueletos son `aria-hidden` y no sustituyen a la información.

## 4. Verificación
- 24 rutas (sesión) → 23 × 200 + 404 esperado; `fail:` en logs = 0.
- Exportaciones: los 4 temas y un tema desconocido → 200; los 5 incluyen `@media print`.
- Flujo real: registrar lectura completada → 302 y la página siguiente trae `data-celebrate="read"` (solo una vez).
- Capturas en `docs/v4/capturas/`: carga, error, vacío y datos del Perfil; diálogos de listas (carga y error); botones enviando; celebración (hojas en el aire); celebración **desactivada** con la pausa (`celebrate=false, hojas=0`).
- Desbordamiento horizontal a 320 px en ficha, perfil, diario y Mis libros: ninguno.

## 5. Sin verificar / pendiente
- No se probó en un navegador real: animaciones en movimiento (solo capturas estáticas), el cierre automático de las hojas, el botón «enviando» al enviar de verdad un formulario ni el reintento con red caída real (se simuló con `fetch` rechazado).
- No se abrió la exportación «BookRoot» en un navegador de escritorio ni se imprimió a PDF.
- Regresión completa de 84 capturas (V3) no repetida tras la V4 (solo los 4 casos de 320 px anteriores).
- Los estados de «pantallas servidas por el servidor» (Home, Diario…) dependen de las propias vistas; no hay esqueletos porque la carga es inmediata (optimización O3 los hará relevantes si la carga pasa a diferida).
