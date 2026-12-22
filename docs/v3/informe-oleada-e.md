# Oleada E · Detalle de libro y búsquedas

Alcance: **solo visual**; la lógica de las acciones (añadir a lista, favoritos, reemplazar…) se mantiene.

| Vista | Cambios |
|---|---|
| `Book/Details` | Ficha `.bookhero` según el prototipo `ui/app-libro.html`. Eliminados el insignia «Work Key» residual, los colores en línea y las alertas manuales. **Los 6 modales manuales pasan a `<dialog>`**. `book-details.js` reescrito para abrir con `showModal()` (el cierre y el fondo los gestiona `ui.js`). |
| `Book/Search` | Se elimina el `<style>` (portada CSS propia de 80 líneas): buscador `.searchbar`, resultados `.resrow` con portada de color estable, estados vacío/sin resultados con `<br-empty>`. |
| `User/Search` | Mismo patrón con `<br-avatar>`; se elimina el `<style>`. |

## Accesibilidad
- Diálogos nativos: foco atrapado, Esc, foco inicial en «Cancelar» en los destructivos.
- Calificación con radios (`fieldset.rate`) + «Quitar calificación»; antes eran `<span>` sin teclado.
- Listas del diálogo: botones con texto oculto que indica si el libro ya está en la lista.
- Tarjetas de resultado: un solo enlace por tarjeta, foco visible.
- Se corrige la clave del nonce (`CSP-Nonce` → `csp-nonce`) en la etiqueta de `book-details.js`.

## Cambios de comportamiento (menores)
- «Eliminar» un libro leído desde la ficha ahora pide confirmación (mismo mecanismo `data-confirm` de la oleada D).
- Botón de pendientes renombrado a «En pendientes · quitar» para que la acción sea explícita.

## Verificación
- Rutas de búsqueda (vacía, con resultados, sin resultados), detalle de libro con y sin interacciones, y las principales del resto de la app → 200; `fail:` en logs = 0.
- Capturas de escritorio/móvil y de los diálogos en `docs/v3/capturas-oleada-e/` (las llamadas `fetch` de listas y favoritos se simularon con los JSON reales de la demo).
- No verificado en navegador real: envío de los formularios de los diálogos (añadir a lista, reemplazar favorito, guardar registro) ni la apertura apilada «lista → confirmar quitar».
