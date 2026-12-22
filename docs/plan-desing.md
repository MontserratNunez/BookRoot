# BookRoot · Plan de diseño visual

Plan por fases para **llevar el diseño nuevo de BookRoot a toda la aplicación**: identidad, sistema de componentes, migración de pantallas y calidad visual y de accesibilidad.

- Guía de referencia (colores, tipografía, componentes): [`desing.md`](desing.md)
- Plan hermano, de rendimiento y consultas: [`plan-improve.md`](plan-improve.md)
- Alcance: todas las pantallas de `BookDiary/Views` (31 vistas, incluidos los layouts).
- Estado de partida: la **landing** ya usa el diseño nuevo y es accesible (WCAG 2.2 AA). El resto de la aplicación sigue con el diseño anterior (Bootstrap por defecto y paleta `--br-*`).

> Este plan solo trata el **diseño visual y la experiencia de uso**. Todo lo relativo a velocidad de carga, consultas a la base de datos, caché y peso de los recursos está en [`plan-improve.md`](plan-improve.md). Los puntos donde ambos se tocan se indican en la sección **Dependencias entre planes**.

---

## 1. Diagnóstico

| # | Hallazgo | Efecto |
|---|---|---|
| V1 | **Tres lenguajes visuales conviven:** la landing nueva, `_Layout` (zona con sesión) y `_LayoutAnonymous` (login, registro, legales). | Salto de identidad al iniciar sesión |
| V2 | **Paleta antigua `--br-*` y Bootstrap por defecto** en formularios, botones, alertas y tarjetas. | Aspecto genérico, "de plantilla" |
| V3 | **Tres juegos de tipografía** según el layout: Playfair + Plus Jakarta (`_Layout`), Playfair + DM Sans (`_LayoutAnonymous`) y Fraunces + Figtree (landing). | Identidad tipográfica partida |
| V4 | **Estados de carga, vacío y error poco cuidados:** spinners sueltos, listas vacías sin guía, mensajes genéricos. | Sensación de producto sin terminar |
| V5 | **Portada de libro sin imagen** resuelta de forma distinta en cada pantalla (icono "Sin portada", cuadro vacío, degradado). | Incoherencia en la pieza más importante del producto |
| V6 | **Estilos de color en línea** y bloques de CSS dentro de las vistas (p. ej. `Interaction/Lists`, `User/EditTopFour`, `User/Profile`). | Difícil de mantener y de unificar |
| V7 | **Iconografía:** 77 iconos distintos de Bootstrap Icons, con estilos y tamaños heterogéneos. | Falta de coherencia en el trazo |
| V8 | **Páginas legales, login, registro y pantallas de error** fuera del sistema de diseño. | Incoherencia en los puntos de entrada |
| V9 | **Accesibilidad:** solo la landing está auditada contra WCAG 2.2 AA. | Resto de pantallas sin garantía |

---

## 2. Objetivos y cómo se medirán

| Área | Meta | Cómo se mide |
|---|---|---|
| Coherencia | **100 % de las pantallas** con los tokens y componentes de `desing.md` | Inventario del §6 y búsqueda de `--br-*` / colores en línea (debe dar 0) |
| Identidad | **Un solo juego de fuentes** (Fraunces + Figtree) en toda la aplicación | Revisión de `Views/Shared/*` |
| Componentes | Todo botón, campo, tarjeta, avatar y portada sale de la biblioteca de componentes | Revisión de código |
| Accesibilidad | **WCAG 2.2 AA** en todas las pantallas | axe + lista de verificación manual (`desing.md` §11) |
| Responsive | Correcto en **320, 390, 768 y 1280 px** | Capturas por *breakpoint* |
| Percepción | Estados de carga, vacío y error diseñados en cada pantalla | Lista de verificación por pantalla (§8) |

---

## 3. Visión general de las fases

| Fase | Foco | Esfuerzo orientativo | Riesgo |
|---|---|---|---|
| **V0** | Auditoría visual y decisiones de diseño | 2–3 días | Bajo |
| **V1** | Fundamentos: tokens, tipografía y layout único | 3–4 días | Medio |
| **V2** | Biblioteca de componentes | 3–5 días | Bajo |
| **V3** | Migración de pantallas por oleadas | 8–12 días | Medio |
| **V4** | Estados, microinteracciones y movimiento | 3–5 días | Bajo |
| **V5** | Calidad visual y accesibilidad continuas | 3–4 días + continuo | Bajo |

Las estimaciones son orientativas (días-persona) y deben afinarse tras la V0.

---

## 4. Detalle por fase

### Fase V0 · Auditoría visual y decisiones (2–3 días) — ✅ Completada

> Resultados en [`v0/auditoria.md`](v0/auditoria.md): inventario con capturas, métricas, mapa de colores, decisiones y prototipos ([`ui/app-inicio.html`](../ui/app-inicio.html), [`ui/app-perfil.html`](../ui/app-perfil.html), [`ui/app-libro.html`](../ui/app-libro.html)). Decisiones: Bootstrap se mantiene y se sobrescribe, iconos como sprite SVG propio, Fraunces + Figtree, barra superior con sesión. Preguntas abiertas en el §8 de la auditoría.

**Objetivo:** saber exactamente qué hay que cambiar y cerrar las decisiones que bloquean el resto.

1. **Inventario de pantallas y componentes:** capturas de las 31 vistas en 3 anchos; lista de componentes usados (botones, formularios, tarjetas, tablas, alertas, modales, avatares, portadas, estrellas…).
2. **Mapa de colores y estilos:** localizar usos de `--br-*`, colores en línea y bloques `<style>` dentro de vistas (V6). Resultado: tabla "antes → después" usando la correspondencia de `desing.md` §2.4.
3. **Decisiones de diseño** (documentarlas en `desing.md`):
   - **Bootstrap:** *(a)* mantenerlo como rejilla y utilidades, sobrescribiendo su apariencia con los tokens, o *(b)* retirarlo por completo. Recomendación: **(a) ahora y (b) al terminar la V3**.
   - **Iconografía:** conjunto único y estilo de trazo (grosor, esquinas, tamaños). Debe coordinarse con el empaquetado (ver Dependencias, **O1**).
   - **Tipografía:** confirmar Fraunces + Figtree para toda la aplicación y la escala de tamaños de las pantallas con mucha información (tablas, listas densas).
   - **Layout con sesión:** estructura de cabecera, navegación (escritorio y móvil), menú de usuario y pie.
4. **Prototipos de las 3 pantallas clave** (Inicio, Perfil, Detalle de libro) en `ui/` como prototipo estático, igual que se hizo con la landing, para validar la dirección antes de portar.

**Hecho cuando:** hay inventario, tabla de equivalencias y las cuatro decisiones aprobadas.

---

### Fase V1 · Fundamentos (3–4 días) — ✅ Completada

> Informe en [`v1/informe.md`](v1/informe.md) y arquitectura en [`desing.md`](desing.md) §13. Hecho: `tokens.css` con puente `--br-*`, layout único (`_LayoutAnonymous` eliminado), Fraunces + Figtree en todo, cabecera/pie nuevos, base accesible. Pendiente de V3: el fondo de las pantallas de autenticación (sin definir todavía).

**Objetivo:** una única base visual compartida.

- **`tokens.css` común:** extraer de `landing.css` los colores, tipografía, radios, sombras y espaciado, según [`desing.md`](desing.md). `landing.css` pasa a importarlo.
- **Puente de compatibilidad:** mientras se migra, mapear los antiguos `--br-*` a los tokens nuevos para que las pantallas sin migrar ya cambien de color sin romperse.
- **Un único layout:** cabecera y pie nuevos con variantes *anónimo* y *con sesión*, que sustituyan a `_LayoutAnonymous` y a la parte común de `_Layout`. Menú móvil accesible.
- **Una sola tipografía** (Fraunces + Figtree) en todos los layouts.
- **Base accesible:** foco visible, enlace "Saltar al contenido", `lang`, jerarquía de encabezados y `prefers-reduced-motion` en el layout común.
- **Textura de papel y fondo** (`body::before`) aplicados de forma global.

**Hecho cuando:** cualquier pantalla, aun sin migrar, muestra la nueva paleta, tipografía y cabecera/pie.

---

### Fase V2 · Biblioteca de componentes (3–5 días) — ✅ Completada

> Informe en [`v2/informe.md`](v2/informe.md), referencia en [`desing.md`](desing.md) §14 y guía viva en [`ui/componentes.html`](../ui/componentes.html). Hecho: `components.css`, 5 Tag Helpers (`br-cover`, `br-stars`, `br-avatar`, `br-alert`, `br-empty`), `<dialog>` + `ui.js`, sprite de 22 iconos y alias para que las vistas sin migrar ya adopten el aspecto nuevo. Los 7 modales manuales restantes y la retirada de los alias se hacen en la V3.

**Objetivo:** piezas reutilizables, accesibles y documentadas.

| Componente | Notas de diseño |
|---|---|
| Botones | Primario, contorno, claro, naranja, peligro; tamaños; estado de carga y deshabilitado |
| Campos de formulario | Etiqueta, ayuda, error, foco; texto, contraseña, selector, casilla, interruptor |
| Tarjeta | Variantes con imagen, con acción y de estadística |
| **Portada de libro** | Imagen real **y respaldo en CSS** único para toda la app (V5); proporción 2:3; tamaños S/M/L |
| Estrellas de valoración | Solo lectura e interactivas; `aria-label`; color `--rust` |
| Avatar | Imagen y respaldo con iniciales; tamaños |
| Insignias y medallas | Logros 1, 5, 10, 25, 50, 100 |
| Alertas y *toasts* | Éxito, información, aviso y error; descartables |
| Modal de confirmación | Para borrar lista, cuenta o interacción; foco atrapado |
| Paginación / "cargar más" | Para Diario, listas y búsquedas |
| Estados vacíos | Ilustración sencilla + texto + acción sugerida |
| Iconos | Conjunto único según la decisión de la V0 |

Cada componente se documenta en `desing.md` con su clase, variantes y reglas de accesibilidad.

**Hecho cuando:** ninguna pantalla nueva necesita CSS propio para botones, campos, tarjetas, avatares o portadas.

---

### Fase V3 · Migración de pantallas por oleadas (8–12 días)

**Objetivo:** aplicar el sistema a toda la aplicación, publicando oleada a oleada.

| Oleada | Pantallas | Motivo |
|---|---|---|
| **A** ✅ | Login, Registro, Recuperar y Restablecer contraseña, Confirmar correo, Reenviar | Primera impresión tras la landing; formularios sencillos. **Fondo en propuesta:** muro de estanterías, ver [`ui/register.html`](../ui/register.html) y [`desing.md`](desing.md) §15 (pendiente de aprobación) |
| **B** ✅ | **Inicio** | Pantalla más visitada: acordar con [`plan-improve.md`](plan-improve.md) (O3) la carga progresiva |
| **C** | Perfil, Top 4, Cambiar avatar | Identidad del usuario; mover los scripts y estilos en línea a archivos |
| **D** | Diario, Listas (índice, detalle, crear) | Uso recurrente |
| **E** | Detalle de libro, Búsqueda de libros y de usuarios | Flujo de descubrimiento |
| **F** | Configuración, Editar perfil, Cambiar contraseña | Baja frecuencia |
| **G** | Privacidad, Términos, Atribuciones, Error y 404 | Contenido estático |

En cada oleada:
1. Sustituir `--br-*`, colores en línea y bloques `<style>` por tokens y componentes.
2. Unificar la **portada de respaldo** y los **estados vacíos**.
3. Revisar jerarquía de encabezados, contraste, foco y navegación por teclado.
4. Probar en los 4 anchos y actualizar las capturas de regresión.

> **Oleada A completada** ([`v3/informe-oleada-a.md`](v3/informe-oleada-a.md)): las seis pantallas de acceso usan `_LayoutAuth` con el muro de estanterías.
>
> **Oleada B completada** ([`v3/informe-oleada-b.md`](v3/informe-oleada-b.md)): Inicio migrado (solo visual; la optimización de carga y consultas queda para el plan de optimización).

> **Oleada C completada** ([`v3/informe-oleada-c.md`](v3/informe-oleada-c.md)): Perfil, Editar Top 4 y Cambiar avatar migrados (solo visual).

> **Oleada D completada** ([`v3/informe-oleada-d.md`](v3/informe-oleada-d.md)): Diario, Mis libros, Listas (índice, detalle, crear) migrados (solo visual).

> **Oleada E completada** ([`v3/informe-oleada-e.md`](v3/informe-oleada-e.md)): Detalle de libro (6 modales → `<dialog>`), Búsqueda de libros y de usuarios migrados.

> **Oleada F completada** ([`v3/informe-oleada-f.md`](v3/informe-oleada-f.md)): Configuración, Editar perfil y Cambiar contraseña migrados (solo visual).

> **Oleada G completada** ([`v3/informe-oleada-g.md`](v3/informe-oleada-g.md)): Privacidad, Términos, Atribuciones, Error y 404 migrados. **Con ella termina la migración de pantallas de la V3**; queda retirar lo provisional (alias `btn-br-*`/`cover-style-*`, puente `--br-*`, `site.css`, iconos de Bootstrap).

**Retirada de Bootstrap:** **se mantiene** (decisión tras la oleada G, ver [`v3/informe-cierre.md`](v3/informe-cierre.md)). Quedan pocas clases en uso (rejilla de utilidades, `.form-control`/`.form-select`, `.alert`, pestañas de «Mis libros» con su JS) y todas están sobrescritas por tokens; quitarlo exigiría reescribir pestañas, cierre de alertas y utilidades sin ganancia visual. Se revisará en la fase de optimización (peso de CSS/JS).

**Hecho cuando:** ninguna vista usa `--br-*` ni los layouts antiguos, y solo se carga Fraunces + Figtree. ✅ **Cumplido** — ver [`v3/informe-cierre.md`](v3/informe-cierre.md).

---

### Fase V4 · Estados, microinteracciones y movimiento (3–5 días)

**Objetivo:** que la aplicación se sienta cuidada en cada momento, no solo en el caso ideal.

- **Estados de carga diseñados:** *skeletons* con la forma real de portadas, listas y tarjetas (el **diseño** visual; la carga progresiva técnica está en O3).
- **Estados vacíos con guía:** "Aún no has leído nada → Busca tu primer libro", "Sin amigos → Descubre lectores", con el mismo estilo en toda la app.
- **Estados de error:** mensajes en lenguaje claro, con acción ("Reintentar") y tono cercano de la marca.
- **Microinteracciones:** botones con relieve, estrellas que se rellenan al valorar, cambio de estado "Leyendo → Completado" con confirmación visual, medalla que aparece al conseguir un logro.
- **Movimiento coherente:** mismas curvas y duraciones que la landing; hojas de otoño solo en puntos de celebración (primer libro completado, logros), con el control de pausa y `prefers-reduced-motion`.
- **Modo impresión / exportación:** revisar que el informe exportable (`ExportLayouts`) use la misma paleta e identidad.

**Hecho cuando:** cada pantalla tiene diseñados sus estados de carga, vacío y error. ✅ **Cumplido** — ver [`v4/informe.md`](v4/informe.md).

---

### Fase V5 · Calidad visual y accesibilidad continuas (3–4 días + continuo)

**Objetivo:** que el diseño no se degrade.

- **axe** automatizado en las pantallas clave y lista de verificación manual: teclado, zoom 200 %, 320 px, `prefers-reduced-motion`, lector de pantalla (`desing.md` §11).
- **Pruebas visuales de regresión:** capturas por pantalla y *breakpoint* (320, 390, 768, 1280 px) usando el **modo demo** (mismos datos siempre).
- **Revisión de contraste** de cada color nuevo antes de incorporarlo (regla del `desing.md`).
- **Documentación viva:** cada componente o variante nueva se añade a `desing.md`.
- **Guía de contribución visual:** una página breve con "qué usar / qué evitar" para quien añada pantallas.

> **Estado de la V5: parcial** ([`v5/informe.md`](v5/informe.md)). Hecho: axe en 32 pantallas (0 violaciones), reflujo 128/128, contraste, tamaño base `100 %`, documentación viva, guía de contribución y lista de verificación. **Pendiente:** línea base de regresión visual (`regresion.ps1 -Actualizar`, sin generar; la comparación no se ha probado) y la verificación manual (teclado, lector de pantalla, zoom, alto contraste).

---

## 5. Priorización

| Prioridad | Qué | Por qué |
|---|---|---|
| **P1** | V1 (tokens, tipografía, layout único) | Hace que *toda* la aplicación cambie de aspecto con poco esfuerzo |
| **P1** | V2 (componentes) | Evita repetir trabajo en cada pantalla |
| **P2** | V3 oleadas A y B (autenticación e Inicio) | Primera impresión y pantalla más visitada |
| **P3** | V3 oleadas C–G | Se pueden publicar de forma incremental |
| **P3** | V4 (estados y microinteracciones) | Pulido que se apoya en componentes y migración |
| **Continuo** | V5 | Desde la V1 |

Camino recomendado: **V0 → V1 → V2 → V3A/B → V4 → V3C–G**, con la V5 desde la V1.

---

## 6. Inventario de pantallas

| Pantalla | Vista | Líneas | Trabajo de diseño |
|---|---|---|---|
| Landing | `Public/Index` | 199 | ✅ Hecho (referencia) |
| Login · Registro · Recuperar · Restablecer · Confirmar · Reenviar | `Authentication/*` | 45–83 | Oleada A: formularios, alertas, errores |
| **Inicio** | `Home/Index` | 327 | Oleada B: portadas, deslizador de más leídos, actividad de amigos |
| Perfil | `User/Profile` | 401 | Oleada C: cabecera de perfil, Top 4, logros |
| Top 4 | `User/EditTopFour` | 472 | Oleada C: selector, portadas, estilos en línea |
| Cambiar avatar | `User/EditProfileImage` | 161 | Oleada C: rejilla de avatares |
| Diario | `Journal/Index` | 159 | Oleada D: agrupación por año/mes, exportación |
| Listas · Detalle · Crear | `List/*`, `Interaction/Lists` | 113–462 | Oleada D: tarjetas de lista, estados vacíos |
| Detalle de libro | `Book/Details` | 468 | Oleada E: portada grande, valoración, estados |
| Búsqueda de libros / usuarios | `Book/Search`, `User/Search` | 184 / 137 | Oleada E: resultados, vacío, error |
| Configuración · Editar perfil · Cambiar contraseña | `User/Config`, `Edit`, `ChangePassword` | 69–111 | Oleada F: formularios |
| Privacidad · Términos · Atribuciones | `Public/*` | 173–199 | Oleada G: tipografía de lectura larga |
| Error · 404 | `Shared/Error`, `NotFound` | 42–46 | Oleada G: tono de marca |

---

## 7. Riesgos y mitigaciones

| Riesgo | Mitigación |
|---|---|
| Migración a medias deja la aplicación incoherente un tiempo | Publicar por **oleadas completas**; el puente de compatibilidad de la V1 reduce el contraste visual entre pantallas |
| Sobrescribir Bootstrap genera conflictos de especificidad | Capa de estilos ordenada (tokens → base → componentes → páginas); revisar en la V1 |
| Retirar Bootstrap rompe maquetaciones | Solo al final de la V3 y con las capturas de regresión como red de seguridad |
| Nuevos colores sin contraste suficiente | Medir antes de incorporar; la tabla del `desing.md` §11 es la referencia |
| Cambios de diseño sin datos reales | Validar con el **modo demo** y con prototipos en `ui/` antes de portar |
| Diferencias de render entre navegadores | Probar en Chrome, Firefox y Safari en las pantallas clave |

---

## 8. Definición de "hecho" (por pantalla)

- Usa solo **tokens y componentes** de `desing.md`; sin `--br-*` ni colores en línea.
- **Una sola tipografía** (Fraunces + Figtree) y el layout común.
- Estados de **carga, vacío y error** diseñados.
- **Portada de libro** y **avatar** con respaldo unificado.
- Cumple la lista de accesibilidad (teclado, contraste, zoom 200 %, `prefers-reduced-motion`, lector de pantalla).
- Probada en **320, 390, 768 y 1280 px**.
- Capturas de regresión actualizadas y `desing.md` al día.

---

## 9. Dependencias entre planes

Estos puntos requieren coordinar este plan con [`plan-improve.md`](plan-improve.md):

| Tema | Decisión de diseño (aquí) | Trabajo técnico (plan-improve) |
|---|---|---|
| Tipografía | **V0/V1:** elegir y unificar Fraunces + Figtree | **O1:** cargarla rápido (`font-display`, *preload*, alojamiento propio) |
| Iconos | **V0:** conjunto y estilo de trazo | **O1:** empaquetarlo ligero (sprite SVG o subconjunto) en lugar de la fuente completa por CDN |
| Portadas | **V2:** componente con respaldo CSS y proporción 2:3 | **O1:** carga en paralelo, `loading="lazy"`, dimensiones reservadas |
| Inicio | **V3-B / V4:** diseño de *skeletons* y orden visual | **O3:** carga progresiva por fragmentos |
| Scripts en línea | **V3:** extraer al migrar cada pantalla | **O1:** archivos cacheables y `defer` |
| Estados de error | **V4:** mensajes y botón "Reintentar" | **O3:** reintentos y *timeouts* con OpenLibrary |

**Orden conjunto recomendado:** O0 y V0 al inicio (línea base y auditoría), después **V1 + O1** (fundamentos y carga) y **O2** (consultas) en paralelo; la V3 arranca cuando la V2 está lista y se beneficia de O1/O2 en Inicio.
