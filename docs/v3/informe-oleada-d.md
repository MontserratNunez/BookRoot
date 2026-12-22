# Oleada D · Diario, Mis libros y Listas

Alcance: **solo visual** (más las confirmaciones accesibles descritas abajo). No se tocan controladores ni consultas.

| Vista | Cambios |
|---|---|
| `Journal/Index` | Se eliminan ~80 estilos en línea y colores ajenos a la paleta. Año/mes/entradas con el nuevo sistema; el modal manual de exportación pasa a `<dialog>` (campos con `label for`, fechas personalizadas con `hidden`). |
| `Interaction/Lists` (Mis libros) | Se elimina el bloque `<style>` (146 líneas). Pestañas `.tabs`, filas `.actrow` con portada de color estable (antes un recuadro vacío). El modal de edición pasa a `<dialog>`; la calificación son radios accesibles (`fieldset.rate`) con «Quitar calificación». |
| `List/Index` | Se elimina el `<style>`; tarjetas `.listcard`, estado vacío `<br-empty>`. |
| `List/Details` | Se elimina el `<style>`; rejilla `.bookgrid`; portada de respaldo coherente con el resto de la app. La carga secuencial de portadas **se mantiene tal cual** (pertenece al plan de optimización, F1). |
| `List/Create` | Se elimina el `<style>` (clases `br-*` propias); formulario con `.field`/`.form-actions`. |

## Corrección de errores detectados
- **Botón «Eliminar» fuera de la tarjeta y botones desalineados** (reportado por la usuaria): la clase `min-w-0` no existía; ahora el bloque de título se encoge y las acciones quedan a la derecha.
- **Eliminar un registro en Mis libros no pedía confirmación** (el formulario tenía una clase sin ningún manejador). Ahora todas las acciones destructivas (eliminar registro, eliminar lista, quitar libro de lista) usan `data-confirm` → `<dialog>` en `ui.js`. Es un cambio de comportamiento intencionado y pequeño.

## Verificación
- Rutas de la oleada (Diario, Mis libros, Listas, detalle de lista, crear lista) y las principales del resto de la app → 200; `fail:` en logs = 0.
- Capturas en `docs/v3/capturas-oleada-d/` (escritorio 1440 y móvil 390), incluidos los diálogos de exportar, editar y confirmar eliminación.
- No verificado: envío real de los formularios de edición/eliminación desde un navegador (solo se ejercitó la apertura de los diálogos y el relleno de campos), exportación del diario y la carga de portadas remotas (la demo no tiene).
