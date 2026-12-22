# Fase V5 · Calidad visual y accesibilidad continuas (parcial)

**Estado: parcialmente completada.** Lo automático está hecho y comprobado; faltan la línea base de regresión visual y la verificación manual.

## 1. Hecho y comprobado
| Entregable | Resultado |
|---|---|
| **axe-core 4.10** (WCAG 2.0/2.1/2.2 A·AA + buenas prácticas) en 32 pantallas, incluidos 8 diálogos abiertos (`ui/tools/accesibilidad.ps1`) | **32/32 sin violaciones.** Se validó con una página de control con fallos a propósito (detectó 4). Hallazgos corregidos: objetivos táctiles < 24 px en los títulos de «Mis libros» (`target-size`, WCAG 2.5.8). Un falso positivo de contraste en la pestaña (axe midió a mitad de una transición) se resolvió terminando las animaciones antes de medir. |
| **Reflujo / desbordamiento** a 320, 390, 768 y 1280 px (`regresion.ps1 -SoloDesbordamiento`) | **128/128 medidas sin desbordamiento**, también con el nuevo tamaño base. Detector validado con un caso de control (908 px de contenido en una ventana de 320 px). |
| **Contraste** de la paleta (`ui/tools/contraste.ps1`) | Todo cumple. Excepción documentada: `--rust` sobre `--paper-2` = 4,05:1 → solo texto grande o decorativo. |
| **Tamaño base de letra** | `html{font-size:100%}` en lugar de 14 px fijos en móvil: respeta el ajuste del navegador. |
| **Documentación viva** | `desing.md` §23 (herramientas, tabla de contraste, reglas). |
| **Guía de contribución visual** | [`../guia-visual.md`](../guia-visual.md) (una página: qué usar / qué evitar, y cómo comprobar). |
| **Lista de verificación** | [`lista-verificacion.md`](lista-verificacion.md), con qué cubre la automatización y qué es manual. |

## 2. No hecho
- **Línea base de regresión visual**: `regresion.ps1 -Actualizar` se interrumpió a ~80 de 128 capturas (a petición, para detener las pruebas); `docs/v5/baseline/` no existe y **la parte de comparación de capturas nunca se ejecutó**, por lo que no está probada.
- **Verificación manual** (lista, puntos 8–13): teclado, lector de pantalla (NVDA/Narrator), zoom 200 %/400 % en navegador real, alto contraste de Windows, impresión del diario exportado, sesión caducada / error 500 / sin conexión.
- `prefers-reduced-motion` real del sistema: solo se probó la pausa y el código.

## 3. Notas técnicas
- Las herramientas requieren Windows, Microsoft Edge y la demo en marcha. Edge se lanza con `--no-sandbox` porque la versión instalada (158) cerraba con error al arrancar con el sandbox en este entorno; solo se usa con páginas locales guardadas de la demo.
- axe-core se descarga una vez a `ui/tools/vendor/axe.min.js` (jsDelivr). Ese archivo es de terceros (MPL-2.0); decide si se versiona o se añade a `.gitignore`.
- Cada ejecución crea y borra perfiles temporales de Edge; si se interrumpe una ejecución pueden quedar procesos `msedge` sin ventana.

## 4. Para cerrar la V5
1. Con la demo en marcha: `powershell -ExecutionPolicy Bypass -File ui\tools\regresion.ps1 -Actualizar` y, a continuación, sin `-Actualizar` para comprobar que la comparación funciona.
2. Recorrer los puntos 8–13 de la lista de verificación.
3. Marcar `plan-desing.md` como cerrada.
