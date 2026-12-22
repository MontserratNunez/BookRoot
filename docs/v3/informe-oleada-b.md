# Fase V3 · Oleada B (Inicio): informe

Segunda oleada de la migración de [`plan-desing.md`](../plan-desing.md). **Solo apartado visual**: la lógica de carga, las consultas y la caché no se han tocado y quedan para el plan de optimización ([`plan-improve.md`](../plan-improve.md)).

- Capturas (escritorio y móvil): [`capturas-oleada-b/`](capturas-oleada-b/)
- Prototipo aprobado: [`ui/app-inicio.html`](../../ui/app-inicio.html)

## 1. Qué cambió en [`Home/Index.cshtml`](../../BookDiary/Views/Home/Index.cshtml)

| Zona | Antes | Ahora |
|---|---|---|
| Cabecera de página | Título "BookRoot" centrado | Etiqueta "Tu rincón de lectura" + título **Inicio** (`.page__head`) |
| Alertas | Ya con `<br-alert>` (V2) | Sin cambios |
| Búsqueda | Tarjeta blanca con título, `input-group` y botón terracota | Tarjeta `.searchbar` de una línea: selector, campo y botón burdeos con icono; título solo para lectores de pantalla; `role="search"` y etiquetas accesibles |
| Más leídos | Tarjetas con portada verde bosque igual para todos y texto blanco | **Deslizador** de portadas CSS en la paleta de libros, con color estable por título (`BookCoverTagHelper.PickVariant`), autor, título, valoración y elevación al pasar el cursor |
| Actividad de seguidos | Tarjeta blanca con caja gris y borde de acento | Tarjetas `.feed__item`: avatar (con inicial si no tiene imagen), usuario, hora con icono y "Leyó *libro* · ★★★★" |
| Estados vacíos | `<br-empty>` (V2) | Sin cambios |
| Iconos | Bootstrap Icons (`bi`) | Sprite propio (0 `bi bi-` en la vista) |
| CSS en línea | Bloque `<style>` de 45 líneas + estilos en línea | **Eliminado**; los patrones pasan a `components.css` §16 |

### Accesibilidad añadida
- Jerarquía `h1` → `h2` con `aria-labelledby` en cada bloque.
- Las valoraciones (que llegan como texto "★★★★") llevan `role="img"` y `aria-label` ("Valoración media: 4 de 5 estrellas", "Calificación: 5 de 5 estrellas"), contando las estrellas en la vista, sin cambiar el modelo.
- Las portadas dibujadas son decorativas (`aria-hidden`): su texto ya está en el título y el autor.
- El deslizador es enfocable por teclado y tiene nombre; las flechas llevan `aria-label`.

## 2. Qué NO se tocó (a propósito)

| Elemento | Motivo |
|---|---|
| Script de la página: `loadCoversSequentially()` con 1 s de espera entre portadas, flechas y selector | Es el hallazgo **F1** de `plan-improve.md` (O1.1) |
| Consultas del controlador/servicio (actividad de amigos, "más leídos") | Hallazgos D1/D2 (O2) |
| Modelos (`HomeViewModel`…) y controlador | Fuera del alcance visual |

Se mantienen los identificadores que usa el script (`searchType`, `searchForm`, `mostReadSlider`, `btnPrevMostRead`, `btnNextMostRead`) y la clase `book-slider-item`. La foto de portada sigue siendo una imagen superpuesta (`.cover__photo`, `data-cover-url`) que el script muestra al cargar; el respaldo CSS queda debajo.

## 3. Componentes nuevos (reutilizables) — `components.css` §16

`.page__head` · `.block` / `.block__head` · `.searchbar` · `.slider` / `.slide` / `.slide__title` / `.slide__meta` · `.arrows` · `.feed` / `.feed__item` / `.feed__who` / `.feed__time` / `.feed__what` · `.cover__photo`. Servirán para Perfil, Listas y Búsqueda.

## 4. Verificación

- **26 rutas** de la aplicación responden bien; sin errores en el log. Búsqueda de libros y de usuarios (el selector del Inicio) también.
- Comprobado en el HTML renderizado: un `h1`, tres `h2`, los 10 libros del deslizador con color estable, todos los identificadores del script presentes, estrellas con texto accesible y ningún icono de Bootstrap.
- Capturas en escritorio y móvil con datos y con un usuario nuevo (estados vacíos).

### Incidencia corregida durante la oleada
La barra de búsqueda salió apilada en vertical: `.card` de Bootstrap fija `flex-direction: column` y mi `.searchbar` solo cambiaba `display`. Se corrigió con `flex-direction: row` explícito.

## 5. Limitaciones

- **Portadas reales:** en el modo demo no hay URLs de portada (sin OpenLibrary), así que solo se ven las portadas CSS. El comportamiento con imágenes no se ha podido ejercitar aquí; el marcado conserva el mismo contrato con el script.
- **El script no se ejecutó en un navegador real:** las flechas y la carga de portadas no se probaron con clics; solo se verificó que todos los elementos que necesitan existen.
- **Texto del tiempo** ("hace 20 hora(s)") viene del controlador y no se ha modificado.

## 6. Siguiente
Oleada C: Perfil, Top 4 y cambio de avatar (usarán `.page__head`, `.block`, `.card`, `.medal` y `.rowbook`).

## 7. Ajuste posterior: barra de búsqueda en móvil

En móvil la barra salía apilada (selector, campo y botón en tres filas). Ahora se mantiene **en una sola fila**, como en escritorio:

- **Selector con icono** cuando falta espacio (≤ 620 px): muestra el icono de **libro** (Libros) o de **usuario** (Usuarios) con un pequeño indicador de despliegue. Sigue siendo un `<select>` nativo: al abrirlo aparecen los nombres **"Libros" y "Usuarios"**, y su valor sigue siendo el nombre accesible para lectores de pantalla y teclado.
- **Botón solo con la lupa** (redondo, 46 px). El texto "Buscar" queda oculto visualmente pero se conserva para lectores de pantalla.
- **Texto de ayuda más corto** ("Nombre del libro o usuario…") para que no se corte.
- Verificado a 390 px y 320 px, con ambos valores del selector; en escritorio no cambia.

**Cómo funciona:** el CSS pinta el icono según `data-value`, que `ui.js` copia desde el selector (`<select data-icon-select>`). Es un patrón reutilizable para otros selectores que deban compactarse en móvil.

**No verificado:** la apertura real de la lista desplegable (en el navegador de pruebas no se pueden abrir los selectores nativos). Las opciones llevan color y fondo propios para que se lean sobre el texto transparente del selector; en móviles el selector nativo del sistema muestra siempre los nombres.
