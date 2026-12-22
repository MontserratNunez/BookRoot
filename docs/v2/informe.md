# Fase V2 · Biblioteca de componentes: informe

Resultado de la **Fase V2** de [`plan-desing.md`](../plan-desing.md). Convierte los componentes sueltos y duplicados en una biblioteca única, y hace que **toda la aplicación adopte el aspecto nuevo sin reescribir las vistas**.

- Guía viva (renderizada con los CSS reales): [`ui/componentes.html`](../../ui/componentes.html)
- Referencia de uso: [`desing.md`](../desing.md) §14
- Capturas de la aplicación tras la V2: [`resumen-escritorio.jpg`](resumen-escritorio.jpg) y [`capturas/`](capturas/)

## 1. Entregables

| Entregable | Dónde |
|---|---|
| CSS de componentes (13 familias + alias heredados) | [`components.css`](../../BookDiary/wwwroot/css/components.css) |
| 6 Tag Helpers de Razor: `br-cover`, `br-stars`, `br-avatar`, `br-medal`, `br-alert`, `br-empty` | [`BookDiary/TagHelpers/`](../../BookDiary/TagHelpers/) |
| Diálogos nativos `<dialog>` y avisos (`BR.toast`) | [`ui.js`](../../BookDiary/wwwroot/js/ui.js) |
| Sprite ampliado a 22 iconos (+ x, alerta, info, papelera, bandeja, estrella) | [`_Icons.cshtml`](../../BookDiary/Views/Shared/_Icons.cshtml) |
| Guía viva de componentes | [`ui/componentes.html`](../../ui/componentes.html) |

### Componentes (según el plan)

| Pedido en el plan | Estado |
|---|---|
| Botones (primario, contorno, claro, naranja, peligro; tamaños; carga/deshabilitado) | ✅ |
| Campos de formulario (etiqueta, ayuda, error, foco; texto, selector, casilla, calificación) | ✅ |
| Tarjeta (básica y clicable) | ✅ |
| **Portada de libro** con respaldo CSS y proporción 2:3, tamaños S/M/L | ✅ |
| Estrellas de valoración (solo lectura e interactivas, con `aria-label`) | ✅ |
| Avatar con respaldo de inicial | ✅ |
| Insignias y medallas con el **arte real** de `images/badges` (conseguidas y bloqueadas) | ✅ |
| Alertas y *toasts* | ✅ |
| Modal de confirmación (`<dialog>`, variante de peligro) | ✅ |
| Paginación / "cargar más" | ✅ (CSS; se conecta a datos en V3) |
| Estados vacíos | ✅ |
| Iconos | ✅ (sprite de 22; el resto se migra en V3) |
| Esqueletos de carga (V4 los usa) | ✅ |

## 2. Adopción inmediata en la aplicación

Sin tocar las vistas, gracias a los **alias de compatibilidad** (`components.css` §13):

- **Todos los botones** (`.btn`, `.btn-primary`, `.btn-outline-*` y los 10 `btn-br-*`) pasan a píldora con la paleta nueva.
- **Formularios y tarjetas** con radios y bordes coherentes; borde de campos ≥ 3:1.
- **Portadas de respaldo** `cover-style-1…4` recoloreadas con la paleta de libros.

Además, adoptados de verdad en código:

- **Cierre de sesión:** el modal de Bootstrap pasa a `<dialog class="dlg">` (primer caso real; foco atrapado, `Esc`, `autofocus` en *Cancelar*).
- **Inicio:** alertas de `TempData` con `<br-alert>` y los dos estados vacíos con `<br-empty>`.

## 3. Limpieza

- **Eliminado** el bloque `<style>` de `Book/Details.cshtml` (158 líneas) que definía 8 variantes de botón con esquinas rectas.
- **Eliminadas** de `site.css` las 3 definiciones `btn-br-primary/outline/ghost` (68 líneas).
- Las reglas de botones de `theme.css` pasaron a `components.css` (una sola fuente).
- `theme.css`: añadido solo lo imprescindible; resto en `components.css`.

## 4. Verificación

- **27 rutas** (anónimas y con sesión, incluidas 404 y la prueba de un usuario nuevo) responden correctamente; sin errores en el log.
- **Tag Helpers probados en ejecución** con un endpoint temporal (ya retirado), que renderizó los cinco con salida HTML correcta: texto escapado, clases del autor conservadas, `aria-label` en español, imagen *lazy* y estados límite.
- Un usuario recién registrado ve el **estado vacío** del Inicio generado por `<br-empty>`.
- La guía viva se revisó visualmente en escritorio.

### Errores encontrados y corregidos durante la fase

| Problema | Causa | Solución |
|---|---|---|
| Botón deshabilitado azul | Bootstrap 5.1 define `:disabled` con más especificidad | Reglas explícitas por variante |
| Medalla "sin conseguir" coloreada | La alternancia de colores (`:nth-child(even)`) ganaba por especificidad | Selector `.medal.medal--off` |
| `class="mb-4"` perdida en los Tag Helpers | `SetAttribute("class", …)` sobrescribe | `MergeClass` fusiona las clases |
| `<br-stars />` sin valor salía vacío | Heredaba el modo "autocerrada" | `TagMode.StartTagAndEndTag` |
| Llave sobrante tras reemplazar alertas en el Inicio | Rango de líneas desfasado | Detectado en revisión y corregido |

## 5. Lo que queda (V3 y V4)

- **Migrar las vistas** a los componentes (oleadas A–G) y eliminar los alias `btn-br-*`, `cover-style-*` y el puente `--br-*`.
- **Los 7 modales manuales** restantes (6 de `Book/Details`, 1 de `Journal`) → `<dialog>`; el de cerrar sesión ya está migrado.
- **Colores en línea** del Diario (títulos azules, portadas), de Mis libros (terracota) y de Detalle de lista.
- **Iconos:** ~70 de Bootstrap Icons siguen en las vistas.
- **Paginación y "cargar más":** hay CSS, falta conectarlo en Diario y búsquedas (depende de `plan-improve.md` O2.3).

## 6. Riesgos y notas

- **Botones más grandes:** el `.btn` de Bootstrap ahora tiene más relleno (`.7rem 1.3rem`). Las vistas que ya usaban `.btn-sm` o utilidades de relleno no cambian; las demás se ven algo más holgadas.
- **Los alias heredados** ocultan deuda: mientras existan, las vistas "parecen" migradas sin estarlo. Se retiran al cerrar la V3.
- **`<dialog>` nativo** requiere navegadores de 2022 en adelante (Safari 15.4+); es el soporte habitual de la aplicación actual.
- **Bootstrap 5.1.0:** sigue pendiente valorar su actualización (`plan-improve.md`).

## 7. Corrección: las insignias son arte real, no discos CSS

Tras la entrega se aclaró que las insignias están en `BookDiary/wwwroot/images/badges/` (6 SVG de 200×240: bronce, plata y oro, con el nombre dentro). La primera versión de `.medal` dibujaba discos con un número en CSS. Se corrigió:

- **`.medal` rehecho** para mostrar el arte real, en proporción 5:6 y sin recortar; bloqueadas en gris y atenuadas. El disco CSS queda solo como respaldo cuando un logro no tiene imagen.
- **Nuevo Tag Helper `<br-medal src name earned locked />`** (con fecha formateada en español y `datetime`).
- **Bug encontrado en el Perfil:** el marcado que pintaba los logros usaba un cuadrado de 110×110 con `object-fit: cover`, que **recortaba la cinta inferior** de la insignia (el arte es 200×240). Ahora usa `.medal`, escapa el nombre del logro y pone `alt=""` con el nombre visible debajo.
- Guía viva y prototipo de Perfil actualizados con las insignias reales; eliminado el CSS de medallas, ya sin uso, de `landing.css`.
- Probado ejecutando el JavaScript real del Perfil con datos de ejemplo (incluido un nombre con `<`, `&` y comillas y un logro sin imagen).
