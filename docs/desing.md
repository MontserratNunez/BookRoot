# BookRoot · Guía de diseño

Esta guía registra la identidad visual de BookRoot tal como está implementada en la landing page. Sirve de referencia para los demás módulos (diario, perfil, listas, autenticación, páginas legales…), de modo que toda la aplicación se sienta como un solo producto.

> **Fuente de verdad en el código**
> - Estilos: [`BookDiary/wwwroot/css/landing.css`](../BookDiary/wwwroot/css/landing.css)
> - Layout: [`BookDiary/Views/Shared/_LayoutLanding.cshtml`](../BookDiary/Views/Shared/_LayoutLanding.cshtml)
> - Vista: [`BookDiary/Views/Public/Index.cshtml`](../BookDiary/Views/Public/Index.cshtml)
> - Prototipo estático: [`ui/index.html`](../ui/index.html)
>
> Si esta guía y el CSS difieren, manda el CSS; actualiza la guía.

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

### 2.4 Correspondencia con la paleta anterior (`site.css`)

El resto de la aplicación todavía usa los tokens antiguos `--br-*`. Al migrar un módulo, sustituir así:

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

Círculo de 46 px con degradado radial ocre (pares en naranja), número en Fraunces 700. Hitos: 1, 5, 10, 25, 50, 100.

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
