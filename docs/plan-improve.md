# BookRoot · Plan de optimización (consultas y carga)

Plan por fases para que la aplicación **cargue y responda más rápido**: menos consultas a la base de datos, menos bytes por página y mejor velocidad percibida.

- Plan hermano, de diseño visual: [`plan-desing.md`](plan-desing.md)
- Guía de diseño de referencia: [`desing.md`](desing.md)
- Alcance: servicios, repositorios y vistas de `BookDiary` que intervienen en el tiempo de respuesta y de carga.

> Este plan solo trata **rendimiento**: consultas, caché, peso de recursos y carga de la página. Todo lo relativo a identidad visual, componentes y migración de pantallas está en [`plan-desing.md`](plan-desing.md). Los puntos donde ambos se tocan están en **Dependencias entre planes** (§9).

> Las estimaciones de esfuerzo son orientativas (días-persona) y deben afinarse tras la Fase O0. **No hay mediciones de rendimiento todavía:** los hallazgos vienen de leer el código, no de perfilar la aplicación en ejecución. Cada mejora debe confirmarse contra la línea base.

---

## 1. Diagnóstico

Hallazgos obtenidos del código, con su ubicación. Ordenados por impacto probable.

### 1.1 Consultas y datos

| # | Hallazgo | Dónde | Efecto |
|---|---|---|---|
| D1 | **N+1 en el Inicio (actividad de amigos):** por cada amigo pide su perfil y todas sus interacciones, y por cada lectura reciente pide el libro. | `HomeService.cs` ~L67-98 | Consultas ≈ 1 + 2·N + M (N amigos, M lecturas recientes), todas en serie |
| D2 | **N+1 en "Más leídos":** hasta 12 consultas (una por mes) y, por cada uno de los 10 libros, otra por el libro y otra por todas sus interacciones. | `HomeService.cs` ~L117-185 | ~20–35 consultas en frío. Se cachea 7 días, pero el primer usuario tras cada expiración o reinicio paga todo |
| D3 | **N+1 en el Diario:** una consulta de libro por cada lectura completada. | `JournalService.cs` ~L56 | Crece con el historial del usuario |
| D4 | **Top 4 del perfil:** una consulta por libro favorito y, si no está en BD, una llamada a OpenLibrary en serie. | `UserService.cs` ~L352 | Latencia acumulada en cada perfil |
| D5 | **Sin selección de columnas ni paginación:** los repositorios traen filas completas y todas las filas (`GetByUser`, `GetCompletedBooksByUserId`, búsqueda de usuarios). | `Persistence/Repositories/*` | Datos de más; se degrada con el uso |
| D6 | **Cliente de Supabase compartido (singleton)** al que el middleware cambia el encabezado `Authorization` en cada petición. | `ServicesRegistration.cs` (`AddSingleton<Supabase.Client>`), `SupabaseRefreshMiddleware.cs` ~L27 | **Riesgo a verificar:** dos peticiones concurrentes de usuarios distintos podrían mezclar sesiones. Además impide paralelizar consultas con seguridad |
| D7 | Caché solo en "Más leídos" (7 días) y en búsquedas de OpenLibrary (10 min). Perfiles y libros se vuelven a pedir en cada página. | `HomeService`, `BookService` | Consultas repetidas de datos casi estáticos |

### 1.2 Carga de página

| # | Hallazgo | Dónde | Efecto |
|---|---|---|---|
| F1 | **Las portadas del Inicio se cargan una a una con 1 s de espera artificial entre cada una.** | `Home/Index.cshtml` `loadCoversSequentially()` | 10 portadas ≈ 9 s hasta verlas todas, aunque la red vaya bien |
| F2 | **Sin compresión de respuestas** (no hay Brotli/Gzip) ni cabeceras de caché propias para estáticos. | `Program.cs` (solo `UseStaticFiles()`) | HTML, CSS y JS viajan sin comprimir |
| F3 | **`wwwroot/lib/bootstrap` pesa 7,3 MB** (distribución completa con SASS, mapas, etc.) y se publica en la imagen. | `wwwroot/lib` | Imagen y despliegues más pesados; archivos sin usar expuestos |
| F4 | **Fuentes:** tres juegos distintos según el layout, descargados desde Google Fonts. | `Views/Shared/*` | Descargas duplicadas al navegar entre zonas |
| F5 | **Iconos:** 77 iconos distintos de Bootstrap Icons (185 usos) cargados como fuente completa desde CDN. | `_Layout.cshtml` L28 | Fuente entera para usar una fracción |
| F6 | **Scripts inline grandes** por vista: `EditTopFour` (472 líneas), `Book/Details` (468), `Interaction/Lists` (462), `User/Profile` (401). | `Views/*` | No se cachean en el navegador, se reenvían con cada HTML |
| F7 | Avatares PNG de ~25–33 KB cada uno (10 en el selector de perfil). | `wwwroot/images/profile-images` | Evitable con WebP/SVG y tamaños correctos |
| F8 | Dependencia de **OpenLibrary** para portadas y búsqueda (HTTP externo, sin reintentos ni *timeout* visibles). | `OpenLibraryService`, vistas | Latencia y fallos fuera de nuestro control |

---

## 2. Objetivos y cómo se medirá

| Área | Meta propuesta | Cómo se mide |
|---|---|---|
| Carga percibida | **LCP ≤ 2,5 s**, **CLS ≤ 0,1**, **INP ≤ 200 ms** (umbrales "buenos" de Core Web Vitals) en móvil de gama media | Lighthouse y DevTools (red limitada) |
| Respuesta del servidor | **TTFB ≤ 800 ms** en Inicio, Diario y Perfil | Cabecera `Server-Timing` y logs |
| Consultas | **≤ 4 llamadas a Supabase por página** (hoy sin medir; ver D1–D3) | Contador por petición en el log |
| Peso | Reducir los bytes transferidos por página (cifra a fijar tras la línea base) | DevTools / Lighthouse |
| Estabilidad | Sin regresiones: las mejoras se protegen con pruebas y presupuestos en CI | Fase O4 |

Los números de "antes" se rellenan en la Fase O0. Hasta entonces las metas de peso son direccionales.

---

## 3. Visión general de las fases

| Fase | Foco | Esfuerzo orientativo | Riesgo | Depende de |
|---|---|---|---|---|
| **O0** | Línea base, instrumentación y riesgo D6 | 2–3 días | Bajo | — |
| **O1** | Victorias rápidas de carga (recursos, compresión, portadas) | 3–4 días | Bajo | O0 |
| **O2** | Consultas: eliminar N+1, índices, paginación y caché | 5–8 días | Medio | O0 |
| **O3** | Velocidad percibida: carga progresiva y resiliencia | 4–6 días | Bajo | O1, O2 |
| **O4** | Calidad continua: pruebas, CI y presupuestos | 3–4 días + continuo | Bajo | O0 (se extiende) |

**O1 y O2 pueden avanzar en paralelo** (personas distintas). O3 recoge lo mejor de ambas.

---

## 4. Detalle por fase

### Fase O0 · Línea base y seguridad del cliente (2–3 días)

**Objetivo:** medir antes de tocar y cerrar el riesgo más serio.

1. **Línea base de rendimiento** en Inicio, Diario, Perfil, Detalle de libro, Listas y Búsqueda: Lighthouse móvil (LCP, TBT, CLS), peso y nº de peticiones, con caché fría y caliente. Guardar los resultados en `docs/`.
2. **Instrumentar el servidor:**
   - Contador de llamadas a Supabase por petición (middleware + `ILogger`) y tiempo total.
   - Cabecera `Server-Timing` (BD, OpenLibrary, vista).
3. **Verificar D6 (cliente compartido y `Authorization` mutable):** prueba de concurrencia con dos usuarios haciendo peticiones simultáneas y comprobando que cada uno ve solo sus datos. Si se confirma, **es un defecto de seguridad y tiene prioridad sobre todo lo demás**: pasar a un cliente por petición (*scoped*) o fijar el token por petición sin estado compartido.
4. **Dataset de pruebas estable:** usar el **modo demo** (`DEMO_MODE`, datos en memoria) para mediciones reproducibles. Ampliar el seed con volumen (cientos de lecturas, decenas de amigos) para provocar los N+1.

**Hecho cuando:** hay una tabla "antes" por página y D6 está confirmado o descartado.

---

### Fase O1 · Victorias rápidas de carga (3–4 días)

**Objetivo:** mejorar la carga sin tocar la lógica de negocio.

| Tarea | Detalle | Resuelve |
|---|---|---|
| O1.1 Portadas en paralelo | Sustituir `loadCoversSequentially()` (1 s entre imágenes) por `loading="lazy"` + `decoding="async"` + `IntersectionObserver`, con `width`/`height` reservados para evitar saltos | F1 |
| O1.2 Compresión | `AddResponseCompression` con **Brotli y Gzip** (HTTPS incluido) | F2 |
| O1.3 Caché de estáticos | `UseStaticFiles` con `Cache-Control: public, max-age=31536000, immutable` para archivos con `asp-append-version`; revisar `Cache-Control` del HTML (corto/privado) | F2 |
| O1.4 Adelgazar Bootstrap | Publicar solo `dist/css/bootstrap.min.css` y `dist/js/bootstrap.bundle.min.js`; excluir SASS, mapas y el resto del paquete del publish y de la imagen Docker | F3 |
| O1.5 Carga de fuentes | Una vez unificadas en el plan de diseño: `font-display: swap`, `preconnect`, *preload* del peso principal y, si procede, alojamiento propio para evitar dependencias externas | F4 |
| O1.6 Empaquetado de iconos | Sustituir la fuente completa por CDN con un **sprite SVG propio** o un subconjunto de la fuente (solo los 77 usados) | F5 |
| O1.7 Imágenes | Avatares a WebP/SVG con tamaños adecuados; revisar `og-image` | F7 |
| O1.8 Scripts | `defer` en los scripts del final; mover los *inline* de más de ~50 líneas a archivos en `wwwroot/js` (cacheables) | F6 |
| O1.9 Landing | `OutputCache` corta para `/` anónima (el contenido es idéntico para todos) | F2 |

**Hecho cuando:** LCP e Inicio mejoran de forma medible frente a la línea base y las portadas aparecen sin esperas artificiales.

---

### Fase O2 · Consultas y datos (5–8 días)

**Objetivo:** pasar de "N consultas por elemento" a "pocas consultas por página".

**O2.1 Repositorios con consultas por lotes**
- Añadir `GetProfilesByIds(ids)` y `GetByUsers(ids, desde)` (operador `In` de PostgREST), y usar el `GetByIds` de libros que ya existe.
- **Inicio – amigos (D1):** de ~`1 + 2N + M` consultas a **3**: (1) ids de amigos, (2) interacciones recientes de todos ellos, (3) libros y perfiles por `In`. Montar el DTO en memoria.
- **Diario (D3):** una consulta `GetByIds` para todos los libros en lugar de una por lectura.
- **Top 4 (D4):** un `GetByExternalIds(keys)`; la llamada a OpenLibrary solo para los que falten y **en paralelo**.

**O2.2 "Más leídos" resuelto en la base de datos (D2)**
- Crear una **vista o función (RPC) en Supabase** que devuelva el top 10 de libros del periodo con su recuento y media de valoraciones, en una sola consulta. Elimina el bucle de 12 meses y los 20+ accesos posteriores.
- Mantener la caché, pero con expiración razonable y *refresh* en segundo plano para que nadie pague el "frío".

**O2.3 Columnas y paginación (D5)**
- Seleccionar solo las columnas necesarias en cada repositorio.
- Paginar o limitar: Diario (por año/mes o "cargar más"), listas largas y búsqueda de usuarios.

**O2.4 Índices en Supabase** (verificar con `EXPLAIN` antes de crear)
- `user_interactions (user_id, status, finished_at)` y `user_interactions (book_id)`
- `follows (follower_id)` y `follows (following_id)`
- `profiles (lower(username))` para la búsqueda
- `books (book_work_key)` (único si procede)

**O2.5 Caché de lectura (D7)**
- `IMemoryCache` para libros y perfiles de uso frecuente (TTL corto, invalidación al actualizar). Evita repetir las mismas consultas entre páginas.

**O2.6 Paralelismo seguro**
- Con el cliente por petición (O0, D6) se pueden lanzar consultas independientes con `Task.WhenAll` (p. ej. en el Inicio: amigos + más leídos + lecturas en curso).

**Hecho cuando:** cada página cumple el presupuesto de **≤ 4 llamadas a Supabase** con el dataset ampliado, y TTFB está dentro del objetivo.

---

### Fase O3 · Velocidad percibida y resiliencia (4–6 días)

**Objetivo:** que la aplicación *responda* rápido aunque haya datos o servicios lentos. (El **diseño** de *skeletons*, vacíos y errores está en la fase V4 de [`plan-desing.md`](plan-desing.md); aquí se implementa la parte técnica.)

- **Carga progresiva del Inicio:** servir primero lo rápido (lecturas en curso) y cargar "Más leídos" y "Actividad de amigos" como **fragmentos parciales** (`fetch` a endpoints que devuelven HTML), de modo que una sección lenta no bloquee la página.
- **Búsqueda:** *debounce*, cancelación de peticiones anteriores (`AbortController`) y caché de resultados recientes.
- **Acciones instantáneas:** actualización optimista al valorar, cambiar estado o añadir a lista, con reversión visible si falla.
- **Precarga inteligente:** `rel="prefetch"` de la página probable siguiente (p. ej. Inicio → Diario) y `preconnect` a `covers.openlibrary.org`.
- **Transiciones entre páginas** (View Transitions donde haya soporte), respetando `prefers-reduced-motion`.
- **Resiliencia con OpenLibrary (F8):** `HttpClient` con *timeout* corto, reintento limitado y *fallback* a la portada CSS cuando no responde; caché propia de resultados.

**Hecho cuando:** el Inicio muestra contenido útil en el primer pintado y una caída de OpenLibrary no degrada la página.

---

### Fase O4 · Calidad continua de rendimiento (3–4 días + continuo)

**Objetivo:** que las mejoras no se pierdan.

- **Lighthouse CI** con presupuestos (LCP, peso, nº de peticiones) que fallen la integración si se superan.
- **Pruebas de repositorio** que fijen el **número de consultas por caso de uso**, de modo que un N+1 nuevo haga fallar una prueba.
- **Prueba de concurrencia** de sesiones (derivada de D6) en la integración continua.
- **Seguimiento en producción:** registrar `Server-Timing`, tasa de error de OpenLibrary y tiempos de las consultas más lentas; revisar tras cada versión.
- **Documentación viva:** actualizar este plan con las cifras "antes/después" de cada fase.

---

## 5. Priorización

| Prioridad | Qué | Por qué |
|---|---|---|
| **P0** | Verificar **D6** (cliente compartido) | Posible mezcla de datos entre usuarios; cuestión de seguridad |
| **P1** | **F1** portadas en paralelo · **D1/D3** N+1 de Inicio y Diario · **F2** compresión | Mayor ganancia con menor esfuerzo |
| **P2** | **D2** "Más leídos" en BD · **F3/F4/F5** peso y fuentes · índices | Ganancia alta, esfuerzo medio |
| **P3** | **O3** carga progresiva y resiliencia | Se apoya en O1 y O2 |
| **Continuo** | **O4** | Desde la O0 |

Camino crítico recomendado: **O0 → (O1 ‖ O2) → O3**, con la O4 arrancando desde la O0.

---

## 6. Inventario de pantallas (trabajo de rendimiento)

| Pantalla | Vista | Líneas | Hallazgos | Fase |
|---|---|---|---|---|
| Landing | `Public/Index` | 199 | Caché de salida | O1.9 |
| **Inicio** | `Home/Index` | 327 | F1, D1, D2 | O1, O2, O3 |
| Perfil | `User/Profile` | 401 | D4, F6 | O1.8, O2 |
| Top 4 | `User/EditTopFour` | 472 | D4, F6 (script de 472 líneas) | O1.8, O2.1 |
| Cambiar avatar | `User/EditProfileImage` | 161 | F7 | O1.7 |
| Diario | `Journal/Index` | 159 | D3, D5 (paginación) | O2 |
| Listas · Detalle · Crear | `List/*`, `Interaction/Lists` | 113–462 | F6 (`Interaction/Lists` 462 L), D5 | O1.8, O2.3 |
| Detalle de libro | `Book/Details` | 468 | F6, F8 | O1.8, O3 |
| Búsqueda de libros / usuarios | `Book/Search`, `User/Search` | 184 / 137 | *Debounce*, F8, D5 | O2.3, O3 |
| Resto (autenticación, ajustes, legales, errores) | `Authentication/*`, `User/*`, `Public/*` | 42–111 | Sin hallazgos propios de rendimiento; se benefician de O1 | O1 |

---

## 7. Riesgos y mitigaciones

| Riesgo | Mitigación |
|---|---|
| Cambiar el cliente de Supabase a *scoped* afecta a toda la capa de datos | Hacerlo detrás de una interfaz ya existente (`ISupabaseClientProvider`) y cubrirlo con pruebas de concurrencia antes y después |
| Consultas por lotes con `In` y listas muy largas (límite de longitud de URL) | Trocear en bloques; paginar |
| La vista o función de "Más leídos" queda fuera del repositorio de código | Versionar el SQL en `docs/` o en una carpeta `db/` y documentar su despliegue |
| La caché sirve datos desactualizados | TTL corto e invalidación explícita al actualizar |
| Optimismo en la UI muestra estados falsos si falla la acción | Reversión visible + mensaje de error |
| Dependencia de OpenLibrary | *Timeouts*, reintento, *fallback* CSS y caché propia de portadas |
| Presupuestos de CI demasiado estrictos bloquean entregas | Empezar en modo aviso y endurecer cuando la línea base sea estable |

---

## 8. Definición de "hecho" (por pantalla)

- Cumple el presupuesto de consultas (**≤ 4**) con el dataset ampliado.
- LCP, CLS e INP dentro de los objetivos en móvil.
- TTFB dentro del objetivo.
- Sin scripts *inline* de más de ~50 líneas (están en `wwwroot/js`, con caché).
- Imágenes con dimensiones reservadas y `loading="lazy"` cuando proceda.
- Prueba que fija el número de consultas del caso de uso.
- Cifras "antes/después" registradas en este documento.

---

## 9. Dependencias entre planes

Estos puntos requieren coordinar este plan con [`plan-desing.md`](plan-desing.md):

| Tema | Decisión de diseño (plan-desing) | Trabajo técnico (aquí) |
|---|---|---|
| Tipografía | **V0/V1:** elegir y unificar Fraunces + Figtree | **O1.5:** cargarla rápido (`font-display`, *preload*, alojamiento propio) |
| Iconos | **V0:** conjunto y estilo de trazo | **O1.6:** empaquetarlo ligero (sprite SVG o subconjunto) en lugar de la fuente completa por CDN |
| Portadas | **V2:** componente con respaldo CSS y proporción 2:3 | **O1.1:** carga en paralelo, `loading="lazy"`, dimensiones reservadas |
| Inicio | **V3-B / V4:** diseño de *skeletons* y orden visual | **O3:** carga progresiva por fragmentos |
| Scripts en línea | **V3:** extraer al migrar cada pantalla | **O1.8:** archivos cacheables y `defer` |
| Estados de error | **V4:** mensajes y botón "Reintentar" | **O3:** reintentos y *timeouts* con OpenLibrary |

**Orden conjunto recomendado:** O0 y V0 al inicio (línea base y auditoría); después **V1 + O1** (fundamentos y carga) y **O2** (consultas) en paralelo; la V3 arranca cuando la V2 está lista y se beneficia de O1/O2 en el Inicio.

---

## 10. Primeros pasos concretos

1. **O0:** añadir el contador de consultas y `Server-Timing`; correr Lighthouse y guardar la línea base.
2. Probar **D6** con dos sesiones simultáneas.
3. Quitar la espera de 1 s en `loadCoversSequentially()` (O1.1) y activar la compresión (O1.2): cambios pequeños con efecto inmediato.
4. Escribir `GetProfilesByIds` / `GetByUsers` y reescribir la actividad de amigos del Inicio (O2.1, D1).
5. Diseñar la vista o función de "Más leídos" en Supabase (O2.2).
