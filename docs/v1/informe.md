# Fase V1 · Fundamentos: informe

Resultado de la **Fase V1** de [`plan-desing.md`](../plan-desing.md). Deja una base visual única para toda la aplicación sin tener que reescribir las 30 vistas.

- Capturas con el layout nuevo: [`capturas/`](capturas/) y resumen [`resumen-escritorio.jpg`](resumen-escritorio.jpg)
- Decisiones previas: [`../v0/auditoria.md`](../v0/auditoria.md) · Guía: [`../desing.md`](../desing.md) §13

## 1. Qué se hizo

| Objetivo del plan | Resultado |
|---|---|
| `tokens.css` común | [`wwwroot/css/tokens.css`](../../BookDiary/wwwroot/css/tokens.css): colores, tipografía, radios y sombras. Lo cargan **todos** los layouts, landing incluida |
| Puente de compatibilidad `--br-*` | Dentro de `tokens.css`. Las variables antiguas apuntan a los tokens nuevos; se **eliminó el redefinido** de `_Layout.cshtml` (el que ponía el terracota) |
| Un único layout | `_Layout.cshtml` con dos variantes (anónima y con sesión). `_LayoutAnonymous` **eliminado**; `_ViewStart` siempre usa `_Layout`. La landing mantiene su layout pero comparte cabecera, pie y estilos base |
| Una sola tipografía | **Fraunces + Figtree** en todos los layouts. Playfair, Plus Jakarta Sans y DM Sans ya no se cargan |
| Base accesible | Enlace "Saltar al contenido", foco visible, `main` enfocable, `lang`, `prefers-reduced-motion`, título de página por vista |
| Textura de papel global | En `theme.css`, como fondo (sin capa de mezcla fija, más barata de pintar) |
| Cabecera y pie nuevos | `.appbar` (con sesión) y `.sitebar` (anónima/landing); `_SiteFooter` (completo o compacto) |

### Arquitectura de CSS

| Archivo | Contenido | Lo cargan |
|---|---|---|
| `tokens.css` | Tokens + puente `--br-*` | `_Layout`, `_LayoutLanding` |
| `shell.css` | Foco, enlace de salto, utilidades, marca, `.sitebar`, `.appbar`, `.sitefoot`, iconos | `_Layout`, `_LayoutLanding` |
| `theme.css` | Variables y reglas para sobrescribir **Bootstrap 5.1** | solo `_Layout` |
| `landing.css` | Solo lo específico de la landing | solo `_LayoutLanding` |
| `site.css` | Heredado (se retira en V3) | solo `_Layout` |

Orden en `_Layout`: bootstrap → site.css → tokens.css → shell.css → theme.css.

## 2. Limpiezas y hallazgos resueltos

- **Boilerplate de plantilla eliminado:** `_Layout.cshtml.css` y `_LayoutAnonymous.cshtml.css` generaban `BookDiary.styles.css` con `a { color: #0077cc }` y `.btn-primary` azul. Eran la causa de los **enlaces azules** por defecto.
- **`@import` inválido** en medio de `site.css` (el navegador lo ignoraba): retirado.
- **Dos paletas con los mismos nombres** (V0 §3.1): resuelto, ya solo existe una.
- **Dato técnico visible:** quitada la etiqueta "Work Key" de `Book/Details`.
- **Cabecera con sesión:** pasa de 7 a 5 entradas (+ botón de usuario con inicial y cierre de sesión). Entrada activa con `aria-current="page"`.
- **Iconos:** sprite SVG propio **incrustado** (`Views/Shared/_Icons.cshtml`, 16 iconos) para la cabecera. Las vistas siguen con Bootstrap Icons hasta su migración (V3).
- **Controles de formulario:** borde con contraste ≥ 3:1 (antes ≈ 1,4:1, incumplía WCAG 1.4.11).

## 3. Verificación

- **26 rutas** (anónimas y con sesión, incluida una 404) responden como se espera; sin errores en el log.
- Una sola familia de fuentes cargada (`Fraunces`); sin referencias a `BookDiary.styles.css`, `navbar-br` ni a las fuentes antiguas.
- Capturas en escritorio y móvil de Inicio, Login, Diario, Perfil, Detalle de libro, Privacidad y landing.

## 4. Lo que sigue viéndose "antiguo" (se aborda en V2/V3)

El puente cambia **color y tipografía**, no la forma de los componentes. Por eso todavía se ven:

- Portadas de respaldo verdes y azul marino (Inicio, Listas) y títulos azules en el Diario → V2 (componente `.cover`) y V3.
- Botones con esquinas casi rectas, tarjetas blancas y formularios pequeños en lienzo vacío → V2.
- Los 7 modales manuales de `Book/Details` y `Journal` → V2 (`<dialog>`).
- Estilos y colores en línea de cada vista → V3 (oleada a oleada).
- Pantallas de autenticación: **sin fondo definido todavía** (decisión del producto, queda pendiente).

## 5. Riesgos y notas

- **Bootstrap 5.1.0 (2021):** versión antigua; sus sobrescrituras son reglas explícitas porque no tiene variables por componente. Conviene valorar su actualización en el plan de optimización.
- **Sprite incrustado:** ~2 KB por página con sesión. Cuando crezca a los ~77 iconos usados, moverlo a un archivo cacheable (`plan-improve.md` O1.6).
- **Puente temporal:** `--br-amber` apunta a burdeos. Es una aproximación: algunos textos y bordes que eran acento ámbar son ahora burdeos. Se afina vista a vista en la V3.
- **Pruebas:** las capturas se hicieron sobre el HTML servido por el modo demo; las partes que cargan con JavaScript (Perfil) no aparecen en ellas.
