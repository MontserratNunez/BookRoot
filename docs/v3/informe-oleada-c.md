# Oleada C · Perfil, Top 4 y cambio de avatar

Alcance: **solo visual**. No se tocan consultas ni controladores; la optimización queda para el plan O0–O4.

## Pantallas migradas
| Vista | Cambios |
|---|---|
| `User/Profile` | Eliminado el bloque `<style>` (86 líneas) y las alertas manuales (`<br-alert>`). Cabecera `.profile` con `<br-avatar>`, acciones del propietario / seguir-dejar de seguir. Secciones `.block`. Top 4 con insignias de posición, logros con `.medal`, «Libros leídos» (ajeno). |
| `User/_CompletedBooksList` | La tabla pasa a lista `.rowbook` con portada, enlace al libro, estrellas y estado vacío `<br-empty>`. |
| `User/EditTopFour` | Eliminado el `<style>` (179 líneas) y los atributos `class` duplicados. Editor `.t4edit`; el modal manual `#confirmDeleteModal` pasa a `<dialog>`. Iconos Bootstrap → sprite. |
| `User/EditProfileImage` | Eliminado el `<style>`. Las opciones son `<button aria-pressed>` dentro de un `<fieldset>`. |

## Contrato JS conservado
Ids/clases usados por los scripts siguen iguales: `#top-four-container`, `#achievements-container`, `#completed-books-container`, `.js-retry-*` (con `data-username`), `#hiddenKey1..4`, `#slotsGrid`, `#slot-N`, `.js-ask-delete`, `.js-move-left/right`, `.js-close-confirm`, `.js-confirm-delete`, `#confirmDeleteModal`, `.js-avatar-option`, `#selectedAvatar`, `#btnSubmitAvatar`.

## Mejoras de accesibilidad
- Botones de quitar/mover con `aria-label`; opciones de avatar con `aria-pressed`.
- Zonas de carga con `role="status"`/`aria-live`, errores con `role="alert"`.
- Diálogo nativo (foco atrapado, Esc, foco inicial en «Cancelar»); el foco se restituye tras quitar o mover.
- Fechas de logros en `es-ES`; HTML escapado en las plantillas JS (incluye comillas simples).

## Verificación
- 16 rutas (perfil propio/ajeno, editores, JSON, resto de la app) → 200; `fail:` en logs = 0.
- Capturas de escritorio (1440) y móvil (390) en `docs/v3/capturas-oleada-c/` (datos JSON simulados con los de la demo).
- No verificado en navegador real: interacción de los botones del editor del Top 4 y del diálogo (la lógica JS se mantuvo; solo cambió el marcado).
