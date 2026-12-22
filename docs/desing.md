# BookRoot · Guía de diseño

Esta guía registra la identidad visual de BookRoot tal como está implementada en la landing page. Sirve de referencia para los demás módulos (diario, perfil, listas, autenticación, páginas legales…), de modo que toda la aplicación se sienta como un solo producto.

> **Fuente de verdad en el código**
> - Estilos: [`tokens.css`](../BookDiary/wwwroot/css/tokens.css) (tokens) · [`shell.css`](../BookDiary/wwwroot/css/shell.css) (cabecera, pie) · [`theme.css`](../BookDiary/wwwroot/css/theme.css) (Bootstrap) · [`landing.css`](../BookDiary/wwwroot/css/landing.css)
> - Layouts: [`_Layout.cshtml`](../BookDiary/Views/Shared/_Layout.cshtml) (aplicación) · [`_LayoutLanding.cshtml`](../BookDiary/Views/Shared/_LayoutLanding.cshtml)
> - Vista: [`BookDiary/Views/Public/Index.cshtml`](../BookDiary/Views/Public/Index.cshtml)
> - Prototipo estático: [`ui/index.html`](../ui/index.html)
>
> Si esta guía y el CSS difieren, manda el CSS; actualiza la guía.
>
> **Planes relacionados:** migración visual por fases en [`plan-desing.md`](plan-desing.md) · optimización de consultas y carga en [`plan-improve.md`](plan-improve.md).

---

## 1. Identidad

**Concepto:** un diario de lectura cálido, hecho a mano y otoñal. Papel de lectura, madera de librería, tinta oscura y hojas que caen. Es un producto **centrado en los libros**, no una red social ruidosa.

**Personalidad**

| Es | No es |
|---|---|
| Cálido, acogedor, tranquilo | Frío, corporativo, tecnológico |
| Editorial, con carácter (serif expresiva) | Genérico, de plantilla Bootstrap |
| Táctil (papel, madera, lomos de libros) | Plano y abstracto |
| Sobrio con toques de juego (hojas, inclinaciones) | Recargado o infantil |

**Tono de voz:** cercano, en español, tuteo ("Lleva el registro de tus lecturas"). Frases cortas, verbos de acción. Sin jerga técnica.

**Nombre:** se escribe `BookRoot`, en una sola palabra, con la tipografía serif en negrita (ver §3). No se parte ni se pone en mayúsculas.

---

## 2. Color

La paleta es **cálida y otoñal**. No se usan azules, grises fríos ni negros puros: el "negro" es un castaño muy oscuro.

### 2.1 Tokens base

Se definen como variables CSS en `:root` de `landing.css`.

| Token | Hex | Rol |
|---|---|---|
| `--ink` | `#2b1810` | Texto principal, títulos. Castaño casi negro |
| `--ink-soft` | `#5b4030` | Texto secundario, párrafos |
| `--paper` | `#f7ecd9` | **Fondo de página** (pergamino) |
| `--paper-2` | `#efdcbc` | Fondo de secciones alternas |
| `--cream` | `#fcf5e7` | Superficies claras sobre fondo oscuro; texto sobre burdeos |
| `--burgundy` | `#6e1f23` | **Color de marca / acción principal** (botones, marca) |
| `--burgundy-deep` | `#3d1216` | Fondos oscuros (sección de exportar), texto sobre ocre |
| `--rust` | `#b4471d` | Acento para énfasis en titulares y etiquetas |
| `--orange` | `#d9722b` | Acento brillante: estrellas, botón secundario sobre oscuro, foco |
| `--ochre` | `#e0a43a` | Acento dorado: fondos de CTA, iconos, subrayados |
| `--moss` | `#5d6330` | Verde musgo, uso puntual (variación de lomos) |
| `--line` | `rgba(43,24,16,.16)` | Bordes y divisores |

Valores auxiliares recurrentes: muted `#7a5d4a` (etiquetas pequeñas), `#4a2a14` (texto sobre ocre).

### 2.2 Paleta de lomos y portadas

Para libros dibujados con CSS (lomos, portadas, pilas). Usar siempre esta familia para mantener la coherencia.

| Clase | Color base | Texto sobre él |
|---|---|---|
| `c-wine` | `#8b2a2f` | crema |
| `c-ochre` | `#e8b04a` | `#3a1a0c` |
| `c-moss` | `#6f7438` | crema |
| `c-rust` | `#c2561f` | crema |
| `c-plum` | `#5a2a3a` | crema |
| `c-cream` | `#f0e0c2` | `#5b4030` |
| `c-brown` | `#7a4a2a` | crema |
| `c-mustard` | `#d9a21f` | `#3a1a0c` |

Madera (estantería): marco `#7d4322`, fondo interior `#2f180b`, balda `#a8622f`.

### 2.3 Reglas de uso

- **Fondo de página:** `--paper`. Alternar con `--paper-2` para separar secciones. Una sección oscura (`--burgundy-deep`) y una de acento (`--ochre`) por página como máximo, para dar ritmo.
- **Acción principal:** siempre burdeos (`--burgundy`) con texto crema. Un solo botón primario por bloque.
- **Acentos (`--rust`, `--orange`, `--ochre`):** para destacar, no para rellenar superficies grandes (salvo la banda ocre del CTA).
- **Texto:** `--ink` para títulos, `--ink-soft` para cuerpo. Sobre fondos oscuros, `--cream`, o `rgba(252,245,231,.74)` para texto secundario.
- **Contraste:** el texto de cuerpo debe seguir cumpliendo WCAG AA. Antes de usar una combinación nueva, comprobar su contraste; `--rust` sobre `--paper` se usa solo para texto grande o en negrita.

### 2.4 Correspondencia con la paleta anterior (histórico)

**Histórico:** `site.css` y los tokens `--br-*` se retiraron al cerrar la V3 (ninguna vista ni hoja los usa). Se conserva la tabla como referencia de la migración. **Ojo:** `_Layout.cshtml` los redefine con valores distintos a los de `site.css` (el acento real de la zona con sesión es el terracota `#c87d55`, no `#c4813a`); la tabla completa con los valores reales está en [`v0/auditoria.md`](v0/auditoria.md) §4. Al migrar un módulo, sustituir así:

| Antiguo (`site.css`) | Nuevo |
|---|---|
| `--br-ink` `#1a1208` | `--ink` `#2b1810` |
| `--br-paper` `#f5f0e8` | `--paper` `#f7ecd9` |
| `--br-cream` `#ede6d4` | `--paper-2` `#efdcbc` / `--cream` |
| `--br-amber` `#c4813a` | `--orange` `#d9722b` o `--ochre` `#e0a43a` |
| `--br-amber-light` `#e8b87a` | `--ochre` |
| `--br-amber-pale` `#faf3e6` | `--cream` |
| `--br-forest` `#2d4a2d` | `--burgundy-deep` (fondos oscuros) |
| `--br-byzantine-blue` `#3a3a5a` | `--burgundy` |
| `--br-muted` `#7a6e5f` | `--ink-soft` |
| `--br-border` | `--line` |

---

## 3. Tipografía

| Uso | Familia | Notas |
|---|---|---|
| Titulares, marca, números destacados | **Fraunces** (variable) | Pesos 300–800. Se usa `font-variation-settings: "SOFT" 60–100` para el aspecto suave |
| Cuerpo, botones, interfaz | **Figtree** | Pesos 400–700 |

Pilas de reserva: `"Iowan Old Style", Georgia, serif` y `system-ui, -apple-system, "Segoe UI", sans-serif`.

Se cargan desde Google Fonts (permitido por la CSP de la app).

### Escala

| Elemento | Tamaño | Peso / estilo |
|---|---|---|
| H1 (hero) | `clamp(2.9rem, 6.4vw, 5.7rem)` | Fraunces 600, `letter-spacing:-.02em`, `line-height:1.04` |
| H2 (sección) | `clamp(2.1rem, 4.4vw, 3.7rem)` | Fraunces 600 |
| H3 (tarjeta) | `1.4rem` | Fraunces 600 |
| Texto lead | `1.14rem`, `line-height:1.75` | Figtree 400, `--ink-soft` |
| Cuerpo | `1.0625rem` (1rem en móvil), `line-height:1.65` | Figtree 400 |
| Texto de tarjeta | `.98rem` | Figtree 400, `--ink-soft` |
| Etiqueta (eyebrow) | `.78rem`, mayúsculas, `letter-spacing:.16em` | Figtree 700, color `--rust` |

Las **cursivas de Fraunces** (`<em>`) se reservan para una palabra o frase de énfasis en un titular.

---

## 4. Forma, espacio y sombras

- **Contenedor:** `.wrap` → `width: min(1180px, 100% - 3rem)`, centrado (2 rem de margen lateral en móvil).
- **Espaciado de sección:** `padding: clamp(4.5rem, 9vw, 8rem) 0`.
- **Radios:** botones `999px` (píldora); tarjetas e imágenes `14px` (`--radius`); panel `20px`; libros `4px 10px 10px 4px` (lomo a la izquierda).
- **Sombra de tarjeta (`--shadow`):** borde interior claro + sombra larga y suave teñida de burdeos: `0 1px 0 rgba(255,255,255,.5) inset, 0 18px 40px -18px rgba(61,18,22,.45)`.
- **Bordes:** `1px solid var(--line)`.
- **Textura:** un grano de papel casi imperceptible sobre toda la página (`body::before`, `mix-blend-mode: multiply`, opacidad `.35`). Da el aspecto de papel; no quitarlo en las páginas nuevas.

---

## 5. Componentes

### 5.1 Botones (`.btn`)

Píldora con relieve: sombra inferior que se "levanta" al pasar el cursor.

| Variante | Clase | Uso |
|---|---|---|
| Primario | `.btn` | Acción principal (burdeos, texto crema) |
| Contorno | `.btn--ghost` | Acción secundaria (borde burdeos; se rellena al hover) |
| Claro | `.btn--light` | Sobre fondos oscuros |
| Naranja | `.btn--orange` | Acción principal sobre fondo oscuro (burdeos profundo) |

Texto: Figtree 700, `.95rem`. Con flecha `↗` (símbolo `#arrow`) que se desplaza en el hover. Padding `.95rem 1.5rem`.

### 5.2 Cabecera (`.nav`)

Pegajosa (`position: sticky`), fondo `--paper` al 88 % con `backdrop-filter: blur(10px)`. Al hacer scroll aparece un borde y una sombra suave (clase `.is-scrolled`). Marca a la izquierda (Fraunces 700, `1.55rem`); a la derecha enlace "Iniciar sesión" (mayúsculas, `.8rem`, subrayado animado) y botón "Registrarse".

### 5.3 Hero

Dos columnas (1.05fr / .95fr). Texto a la izquierda; a la derecha la **estantería**. La estantería toma la altura del bloque de texto: arranca en el titular y acaba en la base de los botones. En pantallas ≤ 980 px pasa debajo, con 400 px de alto.

### 5.4 Estantería (`.stage` › `.bookcase` › `.rack`)

Ilustración hecha solo con HTML/CSS: marco de madera con 4 baldas y libros de colores.

- Lomos: `<i class="c-wine" style="--w:22;--h:80">`. `--w` es el ancho en px y `--h` la altura en % de la balda.
- Variaciones para parecer natural: `lean` / `lean-l` (inclinados), `gap` (hueco), `flat` (pila de libros tumbados).
- Cada lomo tiene una franja superior y se levanta 8 px al hover.
- Decorativa: `aria-hidden` en el interior; el contenedor lleva `role="img"` con `aria-label`.

### 5.5 Características (`.features`)

Cuadrícula de 4 columnas (2 en tablet, 1 en móvil). Cada elemento:

```
figura (imagen o GIF, 4:3)  →  título (H3)  →  descripción
```

La figura tiene radio `14px`, borde y sombra; la imagen se amplía un 5 % al hover (`object-fit: cover`). Las imágenes están en `wwwroot/images/landing/`. Usar proporción **4:3**; admite PNG, SVG y GIF.

### 5.6 Portadas de libro con CSS (`.book`)

Para libros populares y cualquier libro sin portada. Degradado de dos tonos a 150°, lomo oscuro a la izquierda, filete interior y marcapáginas. Título en Fraunces 600, autor en mayúsculas pequeñas con `letter-spacing`. Proporción `2 / 3`. Variantes: `.book--wine`, `--ochre`, `--moss`, `--rust`, `--plum`.

> Es el patrón a seguir como **portada de respaldo** en el resto de la app cuando un libro no tenga imagen (ya aplicado en Perfil, Top 4, Detalle de lista y Diario con `.br-book-cover`).

### 5.7 Estantería de populares (`.shelf`)

Libros alineados sobre una tabla de madera (`::after`) con pie de foto debajo (estrellas ★ en `--orange`, título, autor). Al hover el libro se eleva 14 px y se inclina. En móvil, 2 columnas y los pies van dentro de cada libro.

### 5.8 Sección de acento oscuro (`.export`) y panel

Fondo `--burgundy-deep` con dos resplandores radiales (naranja y ocre). El **panel** es una tarjeta translúcida (`rgba(252,245,231,.06)`, borde `.16`, radio `20px`) con filas de icono circular ocre + título (Fraunces) + descripción. Reutilizable para listas de beneficios o ajustes.

### 5.9 Medallas / logros (`.medal`)

Las insignias son **ilustraciones propias** en [`BookDiary/wwwroot/images/badges/`](../BookDiary/wwwroot/images/badges/) (`badge-01`, `05`, `10`, `25`, `50`, `100`.svg), medallones de bronce, plata y oro con el nombre dentro. Se muestran con `.medal` / `<br-medal>` y **nunca se recortan**: proporción 5:6 (viewBox 200×240), 96 px de ancho. Hitos: 1, 5, 10, 25, 50, 100 lecturas completadas. El nombre siempre va como texto visible debajo (el texto del SVG no llega a los lectores de pantalla) y la imagen lleva `alt=""`. Bloqueadas: en gris y atenuadas, con "(sin conseguir)" solo para lectores de pantalla.

### 5.10 CTA final (`.cta`)

Banda `--ochre`, texto centrado, titular en `--burgundy-deep`, con una frase en cursiva. Un único botón primario.

### 5.11 Pie (`footer`)

Fondo `--ink`, texto `rgba(247,236,217,.62)`, tres columnas (marca y descripción · Plataforma · Legales), títulos de columna en mayúsculas color `--ochre`, línea inferior con copyright y créditos de OpenLibrary.

---

## 6. Movimiento

| Efecto | Detalle |
|---|---|
| Hojas de otoño | 12 en el hero y 8 en el CTA; caen con balanceo (`fall`/`sway`), 14–24 s. Generadas por `landing.js`. Siempre detrás del contenido (`z-index:-1`) |
| Subrayado del titular | Trazo ocre que se dibuja (`stroke-dashoffset`) al cargar |
| Aparición al scroll | `.reveal` → fundido + 26 px de subida (`IntersectionObserver`) |
| Botones | Se elevan 3 px al hover; vuelven al pulsar |
| Lomos y libros | Se elevan al hover (`translateY`) |

**Accesibilidad del movimiento:** con `prefers-reduced-motion: reduce` se desactivan las hojas, las animaciones y las transiciones, y el contenido aparece directamente. Toda animación nueva debe respetar esto.

---

## 7. Responsive

| Breakpoint | Cambios principales |
|---|---|
| `> 980px` | Hero en dos columnas; características en 4 columnas |
| `≤ 980px` | Una columna; estantería debajo (400 px de alto); características en 2 columnas; pie en 2 columnas |
| `≤ 620px` | Se oculta el enlace "Iniciar sesión" de la cabecera; características en 1 columna; populares en 2 columnas con pie dentro del libro; margen lateral de 1 rem |

---

## 8. Accesibilidad

- Enlace "Saltar al contenido" al inicio (`.skip`).
- Foco visible: contorno de 3 px en `--burgundy` (`:focus-visible`), que sobre papel y sobre la banda ocre supera 3:1; en secciones oscuras (`.export`, pie) cambia a `--ochre`. `--orange` no sirve como anillo de foco (2.8:1 sobre papel, 1.5:1 sobre ocre).
- Ilustraciones decorativas con `aria-hidden="true"`; las informativas con `role="img"` + `aria-label` o `alt`.
- Imágenes con `width`/`height` y `loading="lazy"`.
- Estrellas de valoración: `role="img"` con `aria-label="Valoración: 5 de 5 estrellas"`; color `--rust` (≥3:1 como elemento gráfico).
- Idioma de la página: `lang="es"`.

---

## 9. Cómo aplicarlo en otros módulos

1. **Usa los tokens**, no copies los hex. Si el módulo vive en otro layout, enlaza `landing.css` o extrae los tokens a un archivo común (recomendado: `tokens.css` con `:root`).
2. **Layout:** la landing usa `_LayoutLanding` (sin Bootstrap). Las páginas con Bootstrap (`_Layout`, `_LayoutAnonymous`) deben sobrescribir sus variables con los tokens de esta guía en lugar de mezclar paletas.
3. **Componentes:** reutiliza `.btn`, la portada `.book` y el panel antes de crear variantes nuevas.
4. **Imágenes:** capturas reales o GIFs en 4:3; ilustraciones de respaldo en los mismos colores del §2.2.
5. **Nuevas secciones:** respeta el ritmo claro → oscuro → acento y el espaciado del §4.

### Pendiente de migrar

Siguen con el diseño anterior: Privacidad, Términos, Atribuciones, Inicio de sesión, Registro y todas las pantallas de la aplicación con sesión (Home, Diario, Perfil, Listas, Búsqueda).

---

## 10. Qué evitar

- Azules, morados fríos, grises neutros o negro `#000`.
- Sombras negras duras o degradados fluorescentes.
- Mezclar más de dos acentos en una misma tarjeta.
- Sustituir Fraunces/Figtree por otras familias.
- Texto de cuerpo en `--rust`, `--orange` u `--ochre` sobre fondo claro.
- Animaciones que no se puedan desactivar con `prefers-reduced-motion`.

---

## 11. Accesibilidad: auditoría WCAG 2.2 AA (landing)

Revisión realizada sobre la landing. Los contrastes se midieron con la fórmula de WCAG (luminancia relativa).

**Contraste (texto ≥ 4.5:1, gráficos y foco ≥ 3:1)**

| Combinación | Ratio | Estado |
|---|---|---|
| `--ink` / `--paper` | 14.5:1 | OK |
| `--ink-soft` / `--paper` · `--paper-2` | 8.1:1 · 7.0:1 | OK |
| Botón primario (crema / burdeos) | 10.3:1 | OK |
| Botón naranja (`--burgundy-deep` / `--orange`) | 4.9:1 | OK |
| Titular, párrafo y etiqueta del CTA sobre ocre | 7.4 · 5.8 · 5.1:1 | OK |
| Pie (crema 62 % / `--ink`) · títulos ocre | 6.3 · 7.7:1 | OK |
| Portada *Dune*: crema / `#c2561f` | 4.2:1 | **Corregido** → `#a8431a` (5.6:1) |
| Autor sobre portada roja (opacidad .82) | 3.3:1 | **Corregido** (color + opacidad .9 → 4.8:1) |
| Estrellas `--orange` / `--paper-2` | 2.5:1 | **Corregido** → `--rust` (4.1:1) |
| Anillo de foco `--orange` / `--paper` · ocre | 2.8 · 1.5:1 | **Corregido** → `--burgundy` (9.5 · 5.1:1) |

> Regla: **no usar `--orange` ni `--ochre` para texto de cuerpo ni como único indicador de foco sobre fondo claro.**

**Estructura y lectores de pantalla**
- Un único `h1`; jerarquía h1 → h2 → h3 sin saltos. Las columnas del pie son `h2` (antes `h4`, saltaba niveles).
- Cada `section` tiene `aria-labelledby` apuntando a su título.
- Landmarks: `header`, `nav` ("Principal", "Plataforma", "Legales"), `main`, `footer`.
- `main` con `tabindex="-1"` para que el enlace "Saltar al contenido" mueva realmente el foco.
- Iconos de flecha y marcapáginas con `aria-hidden="true"` y `focusable="false"`.
- Las portadas dibujadas de "Libros populares" son `aria-hidden` (su texto ya está en el pie de foto, para no leerlo dos veces).
- `scroll-padding-top` evita que la cabecera fija tape el elemento enfocado (WCAG 2.4.11).

**Movimiento (WCAG 2.2.2 Pausar, detener, ocultar)**
- Botón en la cabecera para **pausar las animaciones decorativas** (hojas). Su etiqueta cambia entre "Pausar…" y "Reanudar…" y la elección se guarda en `localStorage`.
- Con `prefers-reduced-motion: reduce` no hay hojas ni animaciones y el botón se oculta.

**Robustez**
- Si `landing.js` no carga, se retira la clase `js` y el contenido deja de estar oculto por las animaciones de aparición.

**Cómo comprobar una pantalla nueva**
1. Medir contrastes de cada color de texto y de cada borde de control.
2. Navegar solo con teclado (Tab, Shift+Tab, Enter): orden lógico y foco siempre visible.
3. Un solo `h1`, sin saltar niveles.
4. Zoom al 200 % y ancho de 320 px sin scroll horizontal ni texto cortado.
5. Probar con `prefers-reduced-motion` activado.
6. Pasar un lector de pantalla (NVDA o VoiceOver) por el contenido.

---

## 12. Decisiones de la Fase V0 (zona con sesión)

Tomadas durante la auditoría ([`v0/auditoria.md`](v0/auditoria.md)) y validadas con los prototipos [`ui/app-inicio.html`](../ui/app-inicio.html), [`ui/app-perfil.html`](../ui/app-perfil.html) y [`ui/app-libro.html`](../ui/app-libro.html) (estilos en [`ui/app.css`](../ui/app.css)).

| Tema | Decisión |
|---|---|
| **Bootstrap** | Se **mantiene** para rejilla, utilidades y su JavaScript (alertas descartables, plegables). Su aspecto se sobrescribe con los tokens de esta guía. Se valorará retirarlo cuando todas las pantallas estén migradas |
| **Iconos** | **Bootstrap Icons como sprite SVG propio** (solo los usados), sin CDN. Trazo de 2 px, esquinas redondeadas, tamaño `1.15em` heredando el color del texto |
| **Tipografía** | **Fraunces + Figtree** en toda la aplicación; se retiran Playfair Display, Plus Jakarta Sans y DM Sans |
| **Navegación con sesión** | **Barra superior** (`.appbar`) como la de la landing |

### 12.1 Cabecera con sesión (`.appbar`)

- Marca a la izquierda; navegación principal al centro; botón de usuario (avatar + nombre, lleva al Perfil) y botón de cerrar sesión a la derecha.
- **5 entradas:** Inicio · Buscar libros · Mis libros · Mis listas · Diario. "Mi perfil" pasa al botón de usuario.
- Entrada activa: píldora burdeos con texto crema y `aria-current="page"`. Las demás: texto `--ink-soft`, fondo sutil al pasar el cursor.
- ≤ 980 px se ocultan las etiquetas y quedan solo los iconos; ≤ 620 px la navegación pasa a una segunda fila con desplazamiento horizontal.

### 12.2 Componentes nuevos de la zona con sesión

| Componente | Clase | Reglas |
|---|---|---|
| Portada de libro (respaldo único) | `.cover` + `--wine/ochre/moss/rust/plum/brown`, tamaños `--sm`, `--lg` | Proporción 2:3, degradado de dos tonos, lomo, filete interior; título en Fraunces y autor en mayúsculas pequeñas. **Mismo componente en todas las pantallas** cuando no hay imagen |
| Tarjeta | `.card` | Fondo `--cream`, borde `--line`, radio 14 px, sombra suave |
| Campo de formulario | `.field` + `.input` | Etiqueta en mayúsculas pequeñas, borde 2 px, foco con contorno burdeos |
| Alertas | `.alert--ok`, `.alert--error` | Tonos musgo y arcilla, con icono y `role="status"` / `role="alert"` |
| Estado vacío | `.empty` | Icono, frase en Fraunces, explicación y una acción sugerida |
| Esqueleto de carga | `.skeleton` | Mismo tamaño que el contenido final; `aria-busy="true"` en el contenedor |
| Medalla / insignia | `.medal` > `.medal__img` + `.medal__name` + `.medal__date` (`--off` si no conseguida) | Arte real de `images/badges` (5:6, sin recortar); texto "(sin conseguir)" solo para lectores de pantalla |
| Fila de libro | `.rowbook` | Portada mini, título, autor, estrellas y fecha |
| Deslizador | `.slider` + `.slide` | Desplazamiento con *scroll-snap*; enfocable por teclado |
| **Diálogo** | `<dialog>` nativo | Sustituye a los 7 modales manuales: foco atrapado, cierre con `Esc`, `aria-labelledby`. Fondo `rgba(43,24,16,.62)` con desenfoque |
| Calificación interactiva | `fieldset.rate` | Cinco `radio` con etiqueta accesible; se rellena hacia la izquierda al pasar el cursor |

### 12.3 Reglas añadidas

- **Un solo rojo de peligro:** `--danger` `#8f1d1d`.
- **No mostrar identificadores internos** al usuario (p. ej. "Work Key").
- **Sin estilos en línea de color o tipografía;** si hace falta, crear una clase o variante.
- **Los botones principales son burdeos**, no terracota; el terracota anterior (`#c87d55`) desaparece.

---

## 13. Arquitectura de CSS y layout (Fase V1)

Informe completo en [`v1/informe.md`](v1/informe.md).

### 13.1 Archivos

| Archivo | Contenido | Lo cargan |
|---|---|---|
| [`tokens.css`](../BookDiary/wwwroot/css/tokens.css) | **Fuente única de los tokens** de este documento | todos los layouts |
| [`shell.css`](../BookDiary/wwwroot/css/shell.css) | Foco, enlace de salto, utilidades (`.wrap`, `.display`, `.eyebrow`, `.sr-only`), marca, cabeceras, pies e iconos | todos los layouts |
| [`theme.css`](../BookDiary/wwwroot/css/theme.css) | Sobrescritura de Bootstrap 5.1 con los tokens (solo color y tipografía) | `_Layout` |
| [`landing.css`](../BookDiary/wwwroot/css/landing.css) | Solo lo específico de la landing | `_LayoutLanding` |

**Regla:** un color, fuente o radio nuevo se añade **primero a `tokens.css`**. Nunca se copian valores hexadecimales a las vistas.

### 13.2 Layouts

- **`_Layout`** es el layout único de la aplicación; cambia según haya sesión:
  - **Con sesión:** cabecera `.appbar` (marca · 5 entradas · botón de usuario con inicial · cierre de sesión), contenido en `.container` y pie compacto.
  - **Sin sesión:** cabecera `.sitebar` (marca · Iniciar sesión · Registrarse), contenido a ancho completo y pie completo.
- **`_LayoutLanding`** solo para la landing (sin Bootstrap); comparte cabecera `.sitebar`, pie y estilos base.
- `_ViewStart` fija `_Layout`; ya no existe `_LayoutAnonymous`.
- Nombres de clase **sin colisión con Bootstrap** (`.sitebar`, no `.nav`; `.btn-nav`, no `.btn`).

### 13.3 Cabecera con sesión

Entradas: **Inicio · Buscar libros · Mis libros · Mis listas · Diario** (*Mis libros* y *Diario* siguen siendo secciones separadas). "Mi perfil" es el botón de usuario. La entrada activa se calcula con la ruta (`controller`) y lleva `aria-current="page"`.

### 13.4 Puente de compatibilidad `--br-*` (retirado)

Durante la migración, las variables antiguas apuntaban a los tokens nuevos:

| Antigua | Apunta a |
|---|---|
| `--br-ink` · `--br-paper` · `--br-cream` | `--ink` · `--paper` · `--cream` |
| `--br-amber` · `--br-amber-hover` | `--burgundy` · `--burgundy-deep` |
| `--br-amber-light` · `--br-amber-pale` | `--ochre` · `--cream` |
| `--br-forest` · `--br-byzantine-blue` | `--burgundy-deep` · `--burgundy` |
| `--br-muted` · `--br-border` | `--ink-soft` · `--line` |
| `--br-font-serif` · `--br-font-sans` | `--serif` · `--sans` |

**Retirado al cerrar la V3** ([informe](v3/informe-cierre.md)): `tokens.css` ya no define `--br-*`. La tabla se conserva como equivalencia histórica.

### 13.5 Iconos

Sprite SVG propio **incrustado** en [`Views/Shared/_Icons.cshtml`](../BookDiary/Views/Shared/_Icons.cshtml) (16 iconos). Uso:

```html
<svg class="icon" aria-hidden="true" focusable="false"><use href="#i-home"></use></svg>
```

Trazo de 2 px, tamaño `1.15em`, hereda el color. Para añadir un icono se añade su `<symbol id="i-…">` al parcial. Ninguna vista usa ya Bootstrap Icons y la hoja de la CDN dejó de cargarse.

### 13.6 Textura de papel

En la zona con sesión es una imagen de fondo del `body` (`theme.css`); la landing conserva su capa propia. No usar capas fijas con `mix-blend-mode` en pantallas con mucho contenido.

---

## 14. Biblioteca de componentes (Fase V2)

Informe en [`v2/informe.md`](v2/informe.md). **Guía viva** con todos los componentes renderizados con los CSS reales: [`ui/componentes.html`](../ui/componentes.html).

- CSS: [`components.css`](../BookDiary/wwwroot/css/components.css) (carga la última en `_Layout`).
- JS: [`ui.js`](../BookDiary/wwwroot/js/ui.js) (diálogos y avisos).
- Tag Helpers de Razor: [`BookDiary/TagHelpers/`](../BookDiary/TagHelpers/) (registrados en `_ViewImports.cshtml`): `br-cover`, `br-stars`, `br-avatar`, `br-medal`, `br-alert`, `br-empty`.
- Iconos: parcial [`_Icons.cshtml`](../BookDiary/Views/Shared/_Icons.cshtml) (28 iconos).

### 14.1 Resumen de la API

| Componente | Uso | Tag Helper |
|---|---|---|
| **Botón** | `.btn` + `.btn-primary` · `.btn-outline-primary` · `.btn-soft` · `.btn-secondary` · `.btn-danger` · `.btn-outline-danger` · `.btn-warning`; tamaños `.btn-sm` / `.btn-lg`; `.btn-icon` | — |
| **Campo** | `.form-control`, `.form-select`, `.form-check`; envoltorio `.field` con `.field__help` / `.field__error`; estados `.is-invalid` / `.is-valid` | — |
| **Tarjeta** | `.card` (+ `.card--lift` si es clicable) | — |
| **Portada** | `.cover` + `--wine/rust/plum/moss/brown/ochre`, tamaños `--sm` / `--lg`; con imagen: `.cover-img` | `<br-cover title author src size variant />` |
| **Estrellas** | `.stars` (+ `.stars__off`, `--lg`) | `<br-stars value show-value large />` |
| **Calificar** | `fieldset.rate` con 5 `radio` (de 5 a 1) | — |
| **Avatar** | `.avatar` + `--sm/--lg/--xl`; sin imagen: `.avatar--initial` | `<br-avatar src name size alt />` |
| **Etiqueta** | `.pill` | — |
| **Medalla** | `.medal` > `.medal__img` (arte de `/images/badges`), `.medal__name`, `.medal__date`; `.medal--off` si no conseguida; `.medal__disc` solo como respaldo sin imagen | `<br-medal src name earned locked />` |
| **Alerta** | `.alert` + `.alert-success/danger/warning/info` | `<br-alert type="ok\|error\|warning\|info" dismissible>` |
| **Aviso flotante** | `BR.toast('Texto', 'ok\|error\|info')` | — |
| **Diálogo** | `<dialog class="dlg">` + `data-dialog-open="id"` / `data-dialog-close` | — |
| **Paginación** | `ul.pager` y `.more` ("cargar más") | — |
| **Estado vacío** | `.empty` | `<br-empty icon title>texto y acción</br-empty>` |
| **Carga** | `.skeleton` + `--text/--title/--cover/--avatar` | — |
| **Fila de libro** | `.rowbook` | — |

### 14.2 Reglas de uso

- **Un solo botón primario por bloque.** Acciones secundarias: `.btn-soft` o `.btn-outline-primary`. Destructivas: `.btn-outline-danger` en la vista y `.btn-danger` solo dentro del diálogo de confirmación.
- **Siempre con icono decorativo `aria-hidden`** si el botón lleva icono; los botones solo-icono llevan `aria-label`.
- **Portada:** usar siempre `<br-cover>`; nunca dibujar portadas a mano. El color se deduce del título (el mismo libro, el mismo color en toda la app).
- **Medallas:** usar siempre el arte de `images/badges` con `<br-medal>`; nunca fijar un alto cuadrado ni `object-fit: cover` (recorta la cinta con el nombre).
- **Estrellas:** siempre con texto accesible (`<br-stars>` lo hace solo). Color `--rust`; nunca dorado sobre claro.
- **Confirmaciones destructivas:** `<dialog class="dlg dlg--danger">` con el botón **Cancelar** con `autofocus`.
- **Avisos tras una acción:** `<br-alert>` en la página (visible tras redirigir) o `BR.toast` si la acción es asíncrona.
- **Estados vacíos:** explican qué ocurre y ofrecen una acción; nunca un texto suelto.
- **Carga:** esqueleto con el mismo tamaño que el contenido final (evita saltos); contenedor con `aria-busy="true"`.

### 14.3 Equivalencias (migración V3, completada)

| Antiguo | Nuevo |
|---|---|
| `btn-br-primary`, `btn-br-forest` | `btn btn-primary` |
| `btn-br-outline`, `btn-br-forest-outline` | `btn btn-outline-primary` |
| `btn-br-ghost`, `btn-outline-secondary` | `btn btn-soft` |
| `btn-br-danger` | `btn btn-danger` |
| `btn-br-amber` / `btn-br-fav-active` | estado activo: `btn btn-primary` o `btn btn-soft` con `aria-pressed="true"` |
| `btn-br-amber-outline`, `btn-br-fav` | `btn btn-outline-primary` |
| `cover-style-1…4` + `.br-book-cover` / `.br-book-wrapper` | `<br-cover>` |
| Bloques `alert alert-* alert-dismissible …` escritos a mano | `<br-alert>` |
| Cajas "no hay datos" (`p-4 text-center rounded border`) | `<br-empty>` |
| Modales hechos a mano (`display:none; position:fixed…`) y `modal fade` | `<dialog class="dlg">` |
| `<i class="bi bi-…">` | `<svg class="icon"><use href="#i-…"/></svg>` |

Los alias antiguos **se retiraron** de `components.css` al cerrar la V3; la tabla queda como guía de equivalencias.

---

## 15. Fondo de las pantallas de autenticación (propuesta)

Propuesta pendiente de aprobación: [`ui/register.html`](../ui/register.html) (pantalla de registro). Idea del producto: **una librería inmensa**, tomando como referencia un muro frontal de estanterías de madera llenas de libros y objetos.

- **Fondo principal:** muro de estanterías [`ui/img/fondo-estanterias.svg`](../ui/img/fondo-estanterias.svg) (~59 KB, SVG estático): 6 muebles de suelo a techo, lomos de la paleta de libros (§2.2), libros inclinados y apilados, y objetos (reloj, planta, marco, globo, jarrón, lámpara con halo cálido). Sin azules ni tonos fríos.
- **Alternativa:** pasillo en perspectiva [`ui/img/fondo-pasillo.svg`](../ui/img/fondo-pasillo.svg) (~125 KB). Se ve en la propuesta con `register.html?fondo=pasillo`.
- **Regeneración:** los dos son deterministas y se crean con [`ui/tools/generar-estanterias.ps1`](../ui/tools/generar-estanterias.ps1) y [`ui/tools/generar-pasillo.ps1`](../ui/tools/generar-pasillo.ps1) (parámetros de semilla, número de baldas y muebles).

### 15.1 Reglas del layout de autenticación

| Elemento | Regla |
|---|---|
| Imagen | Decorativa: `aria-hidden="true"`, sin texto ni información |
| Velo | Capa de degradado oscuro sobre la imagen para legibilidad (más oscuro en bordes y en la parte central) |
| Tarjeta | Fondo `--cream` **opaco**, máx. 460 px, radio 20 px, anillo translúcido y sombra profunda; el texto nunca se apoya sobre la imagen |
| Cabecera | Transparente sobre el fondo: marca crema + enlace "Iniciar sesión" como botón de contorno con desenfoque |
| Pie | Texto crema (≈ 85 %) con sombra suave, centrado, sobre el velo |
| Movimiento | Una sola entrada suave (0,6 s); sin animación continua, así que no hace falta control de pausa. Respeta `prefers-reduced-motion` |
| Foco | Anillo burdeos en la tarjeta y ocre sobre el fondo oscuro |

### 15.2 Componentes nuevos de la propuesta

- **Campo con icono** (`.fld`): icono a la izquierda, `padding-left` de 2,8 rem; con interruptor de contraseña (`.fld__toggle`, `aria-pressed`, etiqueta que cambia entre "Mostrar" y "Ocultar contraseña").
- **Mejoras de formulario:** `autocomplete` correcto (`username`, `email`, `new-password`), `autocapitalize="none"` en el usuario, ayuda enlazada con `aria-describedby`, error de campo con `aria-invalid`.
- **Iconos nuevos en el sprite** (28 en total): `i-user`, `i-user-plus`, `i-mail`, `i-lock`, `i-eye`, `i-eye-off`.
- **Estados para revisar:** `register.html#error` muestra el resumen de error del servidor y el campo inválido.

### 15.3 Aplicado en la oleada A de la V3 ✅ ([informe](v3/informe-oleada-a.md))

1. Copiar `fondo-estanterias.svg` a `BookDiary/wwwroot/images/` y pasar las reglas `.auth__*` y `.fld` a `components.css` (o `auth.css`).
2. Crear un layout `_LayoutAuth` (o variante de `_Layout`) con fondo, velo, cabecera transparente y pie.
3. Migrar Login, Registro, Olvidé mi contraseña, Reenviar activación, Confirma tu correo y Restablecer contraseña a ese layout.
4. Conservar la validación del servidor (`asp-validation-for`) y el resumen de errores existente.

### 15.4 Nota de rendimiento

El fondo es una sola imagen SVG estática y cacheable (≈ 59 KB sin comprimir, mucho menos con Brotli). No usa filtros ni capas de mezcla. Se carga como `background-image` de un elemento `position: fixed`.

### 15.5 Implementación (oleada A)

- **Layout:** [`_LayoutAuth.cshtml`](../BookDiary/Views/Shared/_LayoutAuth.cshtml), asignado a toda la carpeta `Views/Authentication` con un `_ViewStart.cshtml` propio. Carga solo `bootstrap` (CSS), `tokens`, `shell`, `theme`, `components` y `auth`; sin iconos de Bootstrap ni JS de Bootstrap.
- **Clases:** `.auth__bg`, `.auth__veil`, `.auth__top`, `.auth__link`, `.auth__main`, `.auth__card`, `.auth__head`, `.auth__lead`, `.auth__badge`, `.auth__alt`, `.auth__back`, `.auth__foot` (en [`auth.css`](../BookDiary/wwwroot/css/auth.css)).
- **Patrón de pantalla:** tarjeta → cabecera (etiqueta + título, o insignia con icono + título) → alerta (`<br-alert>`) → formulario con `.field` + `.fld` → botón `btn btn-primary btn-lg w-100` → pie de la tarjeta (`.auth__alt`).
- **Campo:** `<label asp-for>` + `.fld` (icono + `form-control`) + `.field__help` opcional + `<span asp-validation-for class="field__error">`.
- **Mensajes de validación:** siempre en español y definidos en el modelo (`ErrorMessage`).

---

## 16. Patrones de página (oleada B)

Definidos en [`components.css`](../BookDiary/wwwroot/css/components.css) §16 y aplicados en el Inicio ([informe](v3/informe-oleada-b.md)).

| Patrón | Clases | Uso |
|---|---|---|
| Cabecera de página | `.page__head` > etiqueta `.eyebrow` + `h1.display` | Título de cada pantalla con sesión |
| Bloque de contenido | `section.block` > `.block__head` (`h2` + acciones) | Cada sección de una página; separa con ritmo constante |
| Barra de búsqueda | `form.card.searchbar` (selector + campo + botón), `role="search"` | Búsqueda global; etiquetas `sr-only`. En móvil: selector con icono (`select[data-icon-select]`) y botón solo con la lupa (`.searchbar__btn` + `.searchbar__text`), todo en una fila |
| Deslizador de portadas | `.slider` > `a.slide` (`.cover` + `.slide__title` + `.slide__meta` + `.stars`) | Carruseles horizontales con *scroll-snap*; enfocable y con nombre |
| Flechas del deslizador | `.arrows` + `btn btn-soft btn-sm btn-icon` con `aria-label` | Desplazamiento con botones |
| Foto sobre portada CSS | `.cover` > `img.cover__photo` | La imagen real se superpone al respaldo CSS |
| Actividad | `.feed` > `article.card.feed__item` (`br-avatar` + `.feed__who` + `.feed__what`) | Listas de eventos de usuarios |

**Color de portada estable:** `BookCoverTagHelper.PickVariant(titulo)` devuelve el color (`wine`, `rust`, `plum`, `moss`, `brown`, `ochre`) según el título; úsese cuando haya que montar la portada a mano (con foto superpuesta).

## 17. Perfil, Top 4 y avatares (oleada C) — cabecera sustituida por §24

Aplicado en `User/Profile`, `User/EditTopFour`, `User/EditProfileImage` y `User/_CompletedBooksList` ([informe](v3/informe-oleada-c.md)). CSS en `components.css` §17.

- **Cabecera de perfil** `.profile` (tarjeta con `<br-avatar size="xl">`, `.avatar-edit` para el propietario, bio, `.profile__counts`, `.profile__actions`). En móvil se centra en una columna.
- **Top 4** `.top4` (lista ordenada) con insignia de posición `.rank` sobre la portada (`.cover` de color estable o `.cover-img`).
- **Logros** con `.medals` + `.medal` (arte real de `images/badges`, sin recortar).
- **Estados de carga/error** `.state-line` (`--error` con botón «Reintentar»); las zonas son `aria-live="polite"`.
- **Editor del Top 4** `.t4edit` / `.t4slot`: botón de quitar `.t4slot__remove`, flechas `.t4slot__move`, hueco vacío `.t4slot__add`. La confirmación es un `<dialog class="dlg dlg--danger">` con foco inicial en «Cancelar»; tras mover o quitar, el foco se devuelve a un control del hueco afectado.
- **Selector de avatar** `.avatars` / `.avapick`: cada opción es un `<button aria-pressed>`, seleccionado = borde burdeos + marca.
- **Acciones de formulario** `.form-actions` (derecha en escritorio, botones a ancho completo en móvil).

## 18. Diario, Mis libros y Listas (oleada D)

Aplicado en `Journal/Index`, `Interaction/Lists` («Mis libros»), `List/Index`, `List/Details` y `List/Create` ([informe](v3/informe-oleada-d.md)). CSS en `components.css` §18.

- **Diario:** año grande en Fraunces (`.journal__year`), mes como separador en versales (`.journal__month`), entradas como `.rowbook--day` con el día en un círculo ocre (`.dayno`), portada, título y estrellas. La exportación es un `<dialog>`.
- **Mis libros:** pestañas `.tabs` (Bootstrap `nav-pills` reestilizado, con contador `.count`) y filas `.actrow` (portada · datos · acciones). Los botones quedan siempre a la derecha y, en móvil, bajan a su propia fila.
- **Listas:** `.listcard` (título, descripción, contador `.pill`, fecha, acciones). Detalle con rejilla `.bookgrid` / `.bookcard` y botón de quitar `.bookcard__remove`.
- **Confirmaciones destructivas reutilizables:** `<form data-confirm="…" data-confirm-title="…" data-confirm-label="…">`; `ui.js` abre un `<dialog class="dlg dlg--danger">` con el foco en «Cancelar». Sustituye a `confirm()` y a los envíos sin confirmación.
- **Calificación en diálogo:** `fieldset.rate` con radios + botón «Quitar calificación».

## 19. Ficha de libro y búsquedas (oleada E)

Aplicado en `Book/Details`, `Book/Search`, `User/Search` ([informe](v3/informe-oleada-e.md)). CSS en `components.css` §19.

- **Ficha** `.bookhero`: portada grande (`<br-cover size="lg">` o imagen real), título, autor/año, valoración media con `<br-stars>`, bloque `.status` de gestión de lectura y acciones secundarias (lista, favoritos).
- **Diálogos** (los seis, nativos `<dialog class="dlg">`): finalizar lectura (fecha + `fieldset.rate`), listas (`.listpicks`), quitar de lista, favoritos (`.favslots`), reemplazar favorito, quitar favorito. Se apilan con `showModal()`; el cierre es `data-dialog-close` de `ui.js`.
- **Búsquedas**: `.searchbar` (como Inicio) + `.results` / `.resrow`; toda la tarjeta es el enlace (`a::after` con `inset: 0`), con foco visible en la tarjeta.
- **Utilidades JS compartidas** en `ui.js`: `BR.esc()` y `BR.coverVariant()` (mismo color de portada que el Tag Helper).

## 20. Cuenta: configuración y formularios de perfil (oleada F)

Aplicado en `User/Config`, `User/Edit` y `User/ChangePassword` ([informe](v3/informe-oleada-f.md)). CSS en `components.css` §20.

- **Contenedor estrecho** `.narrow` (680 px) con `.page__head`.
- **Configuración**: secciones `.card.setting-card` con filas `.setting` (texto + acción); la zona de peligro usa `.setting-card--danger` y su acción pide confirmación con `data-confirm`.
- **Formularios** `.field` + `.hint` (ayuda) + `.field__error`; prefijo «@» del usuario con `.fld .at`; contraseñas con `.fld.has-toggle` y `auth.js`.
- Botonera `.form-actions` (misma que Top 4 y Crear lista).

## 21. Páginas legales y de error (oleada G)

Aplicado en `Public/Privacy`, `Public/Terms`, `Public/Attributions`, `Shared/Error` y `Shared/NotFound` ([informe](v3/informe-oleada-g.md)). CSS en `components.css` §21.

- **Legales** `.legal`: cabecera centrada (`.legal__head`: eyebrow, título, `.pill` con la fecha) y cuerpo en una `.card.legal__body`. Cada artículo es `.legal__art` (título en Fraunces burdeos, viñetas ocres, enlaces en óxido subrayados). El texto legal **no se modificó**.
- **Atribuciones**: `.credits` / `.credit` (tarjeta por recurso) y `.legal__arthead` con icono del sprite.
- **Error y 404** `.errorpage`: código grande en Fraunces con sombra ocre, título, texto y dos acciones (inicio / regresar).

## 22. Estados, microinteracciones y movimiento (V4)

Informe en [`v4/informe.md`](v4/informe.md). CSS en `components.css` §22 y `shell.css`; JS en `ui.js`.

- **Movimiento:** `--ease: cubic-bezier(.2,.8,.2,1)`, `--t-fast .2s`, `--t-med .4s`, `--t-slow .8s`. Con `prefers-reduced-motion` todo se reduce a ~0; el usuario puede pausar las animaciones decorativas desde el pie (`data-motion-toggle`, clave `lp-motion`).
- **Carga:** `.skeleton` + `--cover/--text/--medal/--row/--w40…w100` dentro de `.skel-*`; siempre con `role="status"` y texto oculto (`BR.skeleton.region`).
- **Vacío:** `.empty` con **título, explicación y una acción** (`BR.emptyState` en JS, `<br-empty>` en Razor). Distinguir propietario / visitante cuando cambie el mensaje.
- **Error:** `.errorbox` con título claro, ayuda y «Reintentar» (`BR.errorState`). Nunca solo «Error».
- **Botón enviando:** `.btn.is-loading` (spinner, sin doble envío); se aplica solo a formularios POST. Excluir con `data-no-loading`.
- **Celebración:** `BR.celebrate()`; únicamente para *primer libro leído / logros*. No usar en otros contextos.
- **Medalla nueva:** `.medal--new` (brillo) + `.medal__new` («¡Nuevo!»).
- **Impresión:** `@media print` oculta navegación, botones y diálogos; las exportaciones comparten `ExportPrint.Css`.

## 23. Calidad visual y accesibilidad continuas (V5)

Informe en [`v5/informe.md`](v5/informe.md). Guía breve para contribuir: [`guia-visual.md`](guia-visual.md). Lista manual: [`v5/lista-verificacion.md`](v5/lista-verificacion.md).

### 23.1 Herramientas (`ui/tools/`)
Se ejecutan con la demo en marcha (`docker compose -f docker-compose.demo.yml up -d`), en Windows con Microsoft Edge.

| Herramienta | Qué comprueba | Salida |
|---|---|---|
| `accesibilidad.ps1` | axe-core 4.10 (WCAG 2.0/2.1/2.2 A·AA + buenas prácticas) sobre 32 pantallas, incluidos 8 diálogos abiertos | código 1 si hay violaciones |
| `regresion.ps1` | desbordamiento horizontal y capturas por pantalla × ancho (320, 390, 768, 1280) frente a la línea base `docs/v5/baseline` (**aún no generada**: ejecutar `-Actualizar` una vez; la comparación no está probada) | código 1 si desborda o cambia > 1,5 % de píxeles; `-Actualizar` renueva la base; `-SoloDesbordamiento` (~1 min) |
| `contraste.ps1` | razón de contraste de los pares de color de la paleta leyendo `tokens.css` | código 1 si alguno incumple |

Las herramientas `accesibilidad.ps1`, `contraste.ps1` y `regresion.ps1 -SoloDesbordamiento` están probadas; **la comparación de capturas de `regresion.ps1` no se ha ejecutado nunca** (la generación de la línea base se interrumpió), así que puede requerir ajustes. Las capturas congelan las animaciones. Los datos de la demo llevan fechas relativas («hace 3 horas»), por lo que se tolera un pequeño porcentaje de diferencias.

### 23.2 Contraste (resultado)
| Texto / figura | Fondo | Razón | Uso |
|---|---|---|---|
| `--ink` | `--paper` · `--cream` · `--paper-2` | 14,5 · 15,6 · 12,6 | texto principal |
| `--ink-soft` | `--paper` · `--cream` · `--paper-2` | 8,1 · 8,7 · 7,0 | texto secundario |
| `--burgundy` | `--paper` · `--cream` | 9,5 · 10,3 | enlaces, botones, foco |
| `--cream` | `--burgundy` · `--burgundy-deep` · `--rust` · `--danger` · `--moss` | 10,3 · 14,9 · 5,0 · 8,2 · 5,9 | texto sobre fondos de color |
| `--rust` | `--paper` · `--cream` | 4,65 · 5,0 | eyebrow y estrellas (texto pequeño permitido) |
| `--rust` | `--paper-2` | **4,05** | **solo texto grande o decorativo** |
| `--burgundy-deep` / `--ink` | `--ochre` | 7,4 / 7,7 | día del diario, posición del Top 4 |
| `--danger` · `--moss` | `--cream` | 8,2 · 5,9 | error · correcto |
| borde de campos (`ink` al 55 %) | campo | 3,8 | componente (≥ 3:1) |

### 23.3 Reglas fijadas en la V5
- **Tamaño base `100 %`** (antes 14 px fijos en móvil): respeta el ajuste de letra del navegador. Comprobado sin desbordamiento a 320 px.
- **Objetivos táctiles ≥ 24 px**: los enlaces de título de las filas usan `min-height: 24px`.
- Los cambios visuales intencionados renuevan la línea base y se documentan aquí.

## 24. Perfil al estilo Letterboxd (aplicado)

Prototipo aprobado: [`ui/perfil-letterboxd.html`](../ui/perfil-letterboxd.html). CSS en `components.css` §24 (bajo `.profile-page`); vista `User/Profile`.

- **Cabecera plana y centrada**, sin tarjeta, en este orden: foto → `@usuario` → descripción → estadísticas (Seguidores · Seguidos, número grande + etiqueta en versalitas con filetes) → botones. Los tres botones **siempre en una línea**; a ≤ 360 px pierden el icono.
- **Secciones** con título pequeño en versalitas, filete inferior y la acción a la derecha.
- **Top 4 siempre en una fila** (también en el teléfono, con portadas, número de posición y títulos reducidos; una palabra larga no ensancha su portada) y **portadas e insignias centradas**.
- Sustituye a la cabecera en tarjeta de la oleada C (§17: `.profile` dentro de `.card`); las reglas antiguas siguen en §17 pero `.profile-page` las anula.
