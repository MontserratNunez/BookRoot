# Fase V0 · Auditoría visual y decisiones de diseño

Resultado de la **Fase V0** de [`plan-desing.md`](../plan-desing.md). Recoge el inventario de pantallas, el estado real del código, las decisiones tomadas y los prototipos que las validan.

- Guía de diseño: [`desing.md`](../desing.md)
- Capturas: [`capturas/`](capturas/) (escritorio 1440 px y móvil 390 px) y hojas de contacto [`indice-0.jpg`](indice-0.jpg), [`indice-1.jpg`](indice-1.jpg), [`indice-2.jpg`](indice-2.jpg)
- Prototipos: [`ui/app-inicio.html`](../../ui/app-inicio.html), [`ui/app-perfil.html`](../../ui/app-perfil.html), [`ui/app-libro.html`](../../ui/app-libro.html) (estilos en [`ui/app.css`](../../ui/app.css))

---

## 1. Resumen

- Se capturaron **25 pantallas** en dos anchos (50 imágenes) con el modo demo.
- La zona con sesión, la de autenticación y la landing son **tres productos visuales distintos**.
- El código acumula **351 estilos en línea, 190 colores sueltos y 306 usos de variables `--br-*`** repartidos por las vistas (sin contar la landing).
- Hay **dos paletas con los mismos nombres de variable**: `site.css` define `--br-amber: #c4813a`, pero `_Layout.cshtml` la redefine como `#c87d55`. La zona con sesión usa la segunda.
- Se tomaron las **cuatro decisiones de diseño** pendientes (§5) y se construyeron **tres prototipos** para validarlas.

---

## 2. Inventario de pantallas

Métricas por vista (sin la landing): líneas, usos de `--br-*`, estilos en línea (`style=`), colores hexadecimales sueltos, bloques `<style>` e iconos de Bootstrap Icons.

### 2.1 Autenticación (layout anónimo)

| Pantalla | Vista | L | `--br-` | style= | hex | `<style>` | iconos | Captura |
|---|---|---|---|---|---|---|---|---|
| Iniciar sesión | `Authentication/Login` | 83 | 2 | 5 | 0 | 0 | 3 | [esc](capturas/login-escritorio.jpg) · [móv](capturas/login-movil.jpg) |
| Crear cuenta | `Authentication/SignUp` | 82 | 2 | 6 | 0 | 0 | 4 | [esc](capturas/signup-escritorio.jpg) · [móv](capturas/signup-movil.jpg) |
| Olvidé mi contraseña | `Authentication/ForgotPassword` | 59 | 3 | 4 | 4 | 0 | 4 | [esc](capturas/forgot-escritorio.jpg) · [móv](capturas/forgot-movil.jpg) |
| Reenviar activación | `Authentication/ResendConfirmation` | 59 | 3 | 4 | 4 | 0 | 4 | [esc](capturas/resend-escritorio.jpg) · [móv](capturas/resend-movil.jpg) |
| Confirma tu correo | `Authentication/CheckEmail` | 45 | 4 | 5 | 5 | 0 | 2 | [esc](capturas/checkemail-escritorio.jpg) · [móv](capturas/checkemail-movil.jpg) |
| Restablecer contraseña | `Authentication/ResetPassword` | 75 | 3 | 4 | 4 | 0 | 5 | *(requiere token; no capturada)* |

### 2.2 Zona con sesión (`_Layout`)

| Pantalla | Vista | L | `--br-` | style= | hex | `<style>` | iconos | Captura |
|---|---|---|---|---|---|---|---|---|
| **Inicio** | `Home/Index` | 327 | 12 | 25 | 2 | 1 | 10 | [esc](capturas/home-escritorio.jpg) · [móv](capturas/home-movil.jpg) |
| Mis libros | `Interaction/Lists` | 462 | 25 | 19 | 28 | 1 | 16 | [esc](capturas/mislibros-escritorio.jpg) · [móv](capturas/mislibros-movil.jpg) |
| Diario | `Journal/Index` | 159 | 3 | 37 | 10 | 0 | 2 | [esc](capturas/journal-escritorio.jpg) · [móv](capturas/journal-movil.jpg) |
| Mis listas | `List/Index` | 160 | 12 | 15 | 4 | 1 | 11 | [esc](capturas/listas-escritorio.jpg) · [móv](capturas/listas-movil.jpg) |
| Detalle de lista | `List/Details` | 226 | 16 | 21 | 8 | 1 | 9 | [esc](capturas/lista-detalle-escritorio.jpg) · [móv](capturas/lista-detalle-movil.jpg) |
| Crear lista | `List/Create` | 113 | 11 | 3 | 18 | 1 | 4 | [esc](capturas/lista-crear-escritorio.jpg) · [móv](capturas/lista-crear-movil.jpg) |
| Buscar libros | `Book/Search` | 184 | 13 | 16 | 9 | 1 | 4 | [esc](capturas/libro-busqueda-escritorio.jpg) · [móv](capturas/libro-busqueda-movil.jpg) |
| **Detalle de libro** | `Book/Details` | 468 | **58** | **56** | 23 | 1 | 14 | [esc](capturas/libro-detalle-escritorio.jpg) · [móv](capturas/libro-detalle-movil.jpg) |
| **Perfil** (propio) | `User/Profile` | 401 | 22 | 28 | 17 | 1 | **20** | [esc](capturas/perfil-escritorio.jpg) · [móv](capturas/perfil-movil.jpg) |
| Perfil (de otro usuario) | `User/Profile` | — | — | — | — | — | — | [esc](capturas/perfil-ana-escritorio.jpg) · [móv](capturas/perfil-ana-movil.jpg) |
| Buscar usuarios | `User/Search` | 137 | 14 | 19 | 2 | 1 | 7 | [esc](capturas/usuarios-busqueda-escritorio.jpg) · [móv](capturas/usuarios-busqueda-movil.jpg) |
| Editar perfil | `User/Edit` | 111 | 10 | 11 | 3 | 1 | 6 | [esc](capturas/editar-perfil-escritorio.jpg) · [móv](capturas/editar-perfil-movil.jpg) |
| Cambiar avatar | `User/EditProfileImage` | 161 | 13 | 13 | 9 | 1 | 5 | [esc](capturas/editar-avatar-escritorio.jpg) · [móv](capturas/editar-avatar-movil.jpg) |
| Editar Top 4 | `User/EditTopFour` | 472 | 20 | 16 | 18 | 1 | 14 | [esc](capturas/editar-top4-escritorio.jpg) · [móv](capturas/editar-top4-movil.jpg) |
| Configuración | `User/Config` | 100 | 5 | 6 | 4 | 1 | 7 | [esc](capturas/config-escritorio.jpg) · [móv](capturas/config-movil.jpg) |
| Cambiar contraseña | `User/ChangePassword` | 69 | 3 | 3 | 4 | 0 | 4 | [esc](capturas/cambiar-clave-escritorio.jpg) · [móv](capturas/cambiar-clave-movil.jpg) |

### 2.3 Públicas y de sistema

| Pantalla | Vista | L | `--br-` | style= | hex | iconos | Captura |
|---|---|---|---|---|---|---|---|
| Landing | `Public/Index` | 199 | 0 | — | 0 | 0 | ✅ diseño nuevo (referencia) |
| Privacidad | `Public/Privacy` | 173 | 4 | 4 | 0 | 2 | [esc](capturas/privacy-escritorio.jpg) · [móv](capturas/privacy-movil.jpg) |
| Términos | `Public/Terms` | 199 | 4 | 4 | 0 | 12 | [esc](capturas/terms-escritorio.jpg) · [móv](capturas/terms-movil.jpg) |
| Atribuciones | `Public/Attributions` | 173 | 14 | 14 | 0 | 4 | [esc](capturas/attributions-escritorio.jpg) · [móv](capturas/attributions-movil.jpg) |
| 404 | `Shared/NotFound` | 42 | 2 | 3 | 2 | 2 | [esc](capturas/notfound-escritorio.jpg) · [móv](capturas/notfound-movil.jpg) |
| Error 500 | `Shared/Error` | 46 | 2 | 3 | 2 | 2 | *(mismo diseño que el 404)* |

> **Limitación de las capturas.** Se hicieron sobre el HTML renderizado por el servidor. Las partes que la página carga después con JavaScript (en el Perfil: Top 4, logros y libros leídos) salen vacías o con el mensaje de error, porque las peticiones no pueden salir del archivo local. Ese contenido se cubre en el prototipo de Perfil.

---

## 3. Hallazgos

### 3.1 Dos paletas con los mismos nombres

| Variable | `site.css` | `_Layout.cshtml` (zona con sesión) |
|---|---|---|
| `--br-amber` | `#c4813a` (ámbar) | **`#c87d55`** (terracota) |
| `--br-ink` | `#1a1208` | **`#2b2623`** |
| `--br-cream` | `#ede6d4` | **`#fcfaf7`** |
| `--br-border` | `rgba(100,80,40,.15)` | **`#e6ded6`** |
| `--br-muted` | `#7a6e5f` | **`#786f68`** |

El color de acento que ve el usuario con sesión es el terracota, no el ámbar documentado. Por eso la tabla de equivalencias de `desing.md` §2.4 se corrige (ver §4).

### 3.2 Color e identidad

- **Colores sueltos más repetidos** (fuera de la landing): `#c87d55` (66 veces), `#ffffff` (31), `#e0d8cf` (17), `#2b2623` (11), `#fdfbf7` (8), `#f2e9d8` (7).
- **Verdes y azules fríos** que no pertenecen a la identidad: `#2d4a2d` / `#1e331e` (verde bosque, portadas del Inicio) y `#3a3a5a` / `#4a6fa5` → `#2b436e` (azules, portadas de listas).
- **Rojos de peligro** distintos: `#9c2a2a`, `#a82218`, `#dc3545`.

### 3.3 Tipografía

Tres juegos distintos, uno por layout:

| Layout | Titulares | Cuerpo |
|---|---|---|
| `_Layout` (con sesión) | Playfair Display | Plus Jakarta Sans |
| `_LayoutAnonymous` | Playfair Display | DM Sans |
| `_LayoutLanding` | **Fraunces** | **Figtree** |

Además hay 19 tamaños de letra distintos escritos en línea.

### 3.4 Layouts y estructura

- **Tres cabeceras y tres pies** diferentes (con sesión, anónimo, landing).
- En las pantallas de autenticación el **fondo cambia** entre pantallas (beige oscuro en login/registro, claro en recuperar/reenviar/confirmar).
- Los formularios son **tarjetas pequeñas centradas en un lienzo muy grande y vacío** (login, registro, configuración, crear lista).
- La navegación con sesión tiene **7 entradas en una sola fila** (Inicio, Buscar libros, Mis libros, Mis listas, Mi perfil, Diario, Cerrar sesión): en móvil no cabe.

### 3.5 Bootstrap

Se usa en todas las vistas (los números son de clases en las vistas con sesión y públicas):

| Uso | Ocurrencias |
|---|---|
| Utilidades `d-flex` | 140 |
| Botones `btn btn-*` / `btn-outline-*` | 46 / 26 |
| Alertas `alert` | 32 |
| Insignias `badge` | 27 |
| `form-control` | 24 |
| Rejilla `row` / `col-*` / `container` | 29 / 29 / 20 |
| Tarjetas `card` | 20 |

**JavaScript de Bootstrap:** `data-bs-dismiss` (23), `data-bs-toggle` (5), `data-bs-target` (5). Se usa para cerrar alertas y el menú plegable; los modales **no** son los de Bootstrap.

### 3.6 Componentes con inconsistencias

| Componente | Estado actual |
|---|---|
| **Botones** | Mezcla de Bootstrap (`btn btn-amber`, `btn-outline-secondary`) y **10 variantes propias** `btn-br-*` (`ghost` ×19, `primary` ×7, `danger` ×5, `forest`, `amber`, `fav`…) con significados solapados |
| **Modales** | **7 modales hechos a mano** (`display:none; position:fixed; z-index…` con estilos en línea): 6 en `Book/Details` y 1 en `Journal`. Sin `role="dialog"`, sin atrapar el foco y sin cierre con `Esc` garantizado |
| **Portadas de respaldo** | Cada pantalla la resuelve distinto: verde bosque (Inicio), azul marino (Listas), degradado terracota (Mis libros, 3 veces), icono "Sin portada" (Detalle de lista, Perfil), nada (Diario) |
| **Alertas** | Bootstrap con estilos en línea para esquinas y sombra |
| **Iconos** | 77 iconos distintos de Bootstrap Icons (185 usos), sin criterio de tamaño ni trazo |
| **Datos técnicos visibles** | `Book/Details` muestra al usuario "Work Key: …" (identificador interno) |
| **Estados vacío / error** | Mensajes sueltos ("Error al cargar…", "No se pudo cargar la lista…") sin patrón común |

### 3.7 Accesibilidad (impresión inicial, fuera del alcance de esta fase)

Los modales hechos a mano, las estrellas sin texto alternativo y los estilos de foco por defecto de Bootstrap necesitan revisión. Se aborda en V2 (componentes) y V5.

---

## 4. Mapa de colores: antes → después

Corrige y amplía la tabla de [`desing.md`](../desing.md) §2.4. Se incluyen los valores reales de la zona con sesión.

| Antes | Valor | Después (token) | Notas |
|---|---|---|---|
| Acento terracota (`--br-amber` en `_Layout`) | `#c87d55` | `--burgundy` (acción principal) / `--rust` (énfasis) | Botones principales pasan a burdeos; enlaces y destacados a óxido |
| Acento hover | `#b06943` | `--burgundy-deep` | |
| Ámbar de `site.css` | `#c4813a` | `--ochre` / `--orange` | Solo para iconos, subrayados y estrellas |
| Tinta (`--br-ink`) | `#2b2623` · `#1a1208` | `--ink` `#2b1810` | |
| Fondo de página | `#fdfbf7` · `#fcfaf7` · `#f5f0e8` | `--paper` `#f7ecd9` | |
| Superficie de tarjeta | `#ffffff` · `#ede6d4` | `--cream` `#fcf5e7` | Evitar blanco puro |
| Borde | `#e0d8cf` · `#e6ded6` | `--line` | |
| Texto secundario | `#786f68` · `#7a6e5f` | `--ink-soft` `#5b4030` | Sube el contraste |
| Verde bosque (portadas Inicio) | `#2d4a2d` | Portadas de la paleta de libros (`desing.md` §2.2) | Una portada por título, no un color único |
| Azul marino (portadas Listas) | `#3a3a5a` · `#4a6fa5` | Portadas de la paleta de libros | |
| Peligro | `#9c2a2a` · `#a82218` · `#dc3545` | `--danger` `#8f1d1d` | Un solo rojo |
| Éxito (alertas) | verde Bootstrap | tono musgo `#f0f2dd` / `#3c4118` | |

---

## 5. Decisiones de la Fase V0

Aprobadas con el responsable del producto.

| # | Tema | Decisión | Consecuencia |
|---|---|---|---|
| 1 | **Bootstrap** | **Mantenerlo** como rejilla, utilidades y JS (alertas, plegables) y **sobrescribir su aspecto** con los tokens. Se valorará retirarlo al terminar la V3 | Sin reescritura masiva; hay que ordenar las capas de CSS para que los tokens ganen en especificidad |
| 2 | **Iconos** | **Bootstrap Icons empaquetado como sprite SVG propio**, solo con los iconos usados, sin CDN | Mismo trazo que hoy; coordinar con O1.6 (`plan-improve.md`). Los prototipos ya usan un sprite propio |
| 3 | **Tipografía** | **Fraunces + Figtree** en toda la aplicación | Se elimina Playfair, Plus Jakarta Sans y DM Sans (V1) |
| 4 | **Navegación con sesión** | **Barra superior como la de la landing**, con menú de usuario | Se reduce a 5 entradas principales + avatar y salida (ver §6) |

### Propuestas derivadas (a confirmar en V1/V2)

- **Navegación:** 5 entradas (*Inicio, Buscar libros, Mis libros, Mis listas, Diario*) + botón de usuario (avatar + nombre → Perfil) + botón de cerrar sesión. Hoy son 7 entradas; "Mi perfil" pasa al botón de usuario. En móvil, la fila se desplaza horizontalmente bajo la marca.
- **Diálogos con el elemento nativo `<dialog>`** (foco atrapado, `Esc`, `aria-labelledby`) en lugar de los 7 modales manuales.
- **Una sola portada de respaldo** (`.cover`): degradado de dos tonos con título y autor, mismo componente en todas las pantallas (V2).
- **Quitar datos técnicos** (Work Key) de la interfaz.
- **Un solo rojo de peligro** y alertas con la paleta nueva.

---

## 6. Prototipos

Tres pantallas clave, diseñadas con los tokens de la landing y los componentes candidatos. Se abren directamente en el navegador (no necesitan servidor).

| Prototipo | Archivo | Qué valida |
|---|---|---|
| **Inicio** | [`ui/app-inicio.html`](../../ui/app-inicio.html) | Cabecera con sesión; alerta; búsqueda; deslizador de "Más leídos" con portadas CSS; actividad de seguidos; **estados de carga (esqueleto) y vacío** |
| **Perfil** | [`ui/app-perfil.html`](../../ui/app-perfil.html) | Tarjeta de perfil con avatar editable y acciones; **Top 4** con posición; **logros** (conseguidos y bloqueados, con texto para lectores de pantalla); lista de libros leídos |
| **Detalle de libro** | [`ui/app-libro.html`](../../ui/app-libro.html) | Portada grande; valoración media; acciones de lectura; **diálogo nativo** "Finalizar lectura" (abre con el botón o con `app-libro.html#leido`) con calificación accesible |

Componentes reutilizables que salen de los prototipos (todos en [`ui/app.css`](../../ui/app.css)): botones (`.btn`, `--ghost`, `--soft`, `--danger`, `--sm`), cabecera con sesión (`.appbar`), tarjeta (`.card`), portada (`.cover` y tamaños), estrellas, avatar, alerta, campo de formulario, estado vacío, esqueleto, medalla, fila de libro, deslizador, diálogo.

---

## 7. Siguientes pasos (Fase V1)

1. Extraer los tokens de `ui/app.css` y `landing.css` a un único **`tokens.css`**.
2. Crear el **puente de compatibilidad**: redefinir `--br-*` apuntando a los tokens nuevos (y eliminar el redefinido de `_Layout.cshtml`) para que todas las pantallas cambien de paleta sin tocarlas.
3. Crear el **layout único** a partir de `.appbar` y del pie, con variantes anónima y con sesión.
4. Cargar **Fraunces + Figtree** en todos los layouts y retirar el resto.
5. Empaquetar el **sprite de iconos** (coordinar con O1.6).

---

## 8. Preguntas abiertas (resueltas)

- **¿"Mis libros" y "Diario" separados o fundidos?** → **Separados.**
- **¿Las pantallas de autenticación llevan la estantería de la landing?** → **No.** Llevarán un fondo propio que **aún no está definido** (pendiente, se aborda en la oleada A de la V3).
- **¿Hojas de otoño en la zona con sesión?** → **Solo en la landing y en los logros.**
