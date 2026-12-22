# Fase V3 · Oleada A (autenticación): informe

Primera oleada de la migración de pantallas de [`plan-desing.md`](../plan-desing.md). Aplica el fondo aprobado (muro de estanterías, [`desing.md`](../desing.md) §15) y el sistema de componentes de la V2 a las seis pantallas de acceso.

- Capturas (escritorio y móvil, incluidos los estados de error): [`capturas-oleada-a/`](capturas-oleada-a/) · resumen: [`resumen-oleada-a.jpg`](resumen-oleada-a.jpg)
- Propuesta de origen: [`ui/register.html`](../../ui/register.html)

## 1. Pantallas migradas

| Pantalla | Vista | Cambios |
|---|---|---|
| Iniciar sesión | `Login` | Tarjeta nueva, campos con icono, interruptor de contraseña, `<br-alert>` para éxito/error, `autocomplete` correcto |
| Crear cuenta | `SignUp` | Ayuda enlazada (`aria-describedby`), `autocapitalize="none"` en el usuario, resumen de errores con icono |
| Olvidé mi contraseña | `ForgotPassword` | Insignia con icono de llave, mismo patrón |
| Reenviar activación | `ResendConfirmation` | Insignia con icono de correo |
| Confirma tu correo | `CheckEmail` | Insignia con icono de correo confirmado |
| Nueva contraseña | `ResetPassword` | Dos campos con interruptor; conserva los campos ocultos de los tokens |

Se conserva toda la lógica: modelos, `asp-for`, validación de servidor y de cliente, `TempData`, antiforgery y los campos ocultos de `ResetPassword`.

## 2. Qué se añadió

| Elemento | Dónde |
|---|---|
| Layout propio `_LayoutAuth` (con un `_ViewStart` de carpeta: todas las vistas de `Authentication` lo usan sin declararlo) | [`Views/Shared/_LayoutAuth.cshtml`](../../BookDiary/Views/Shared/_LayoutAuth.cshtml) |
| Estilos del layout: fondo, velo, tarjeta, cabecera y pie | [`css/auth.css`](../../BookDiary/wwwroot/css/auth.css) |
| Fondo: muro de estanterías (SVG de ~59 KB) | [`images/auth-library.svg`](../../BookDiary/wwwroot/images/auth-library.svg) |
| Componente **campo con icono** (`.fld`, `.fld__toggle`) y estilos de validación | `css/components.css` §15 |
| Mostrar / ocultar contraseña (delegado, sin JS en línea) | [`js/auth.js`](../../BookDiary/wwwroot/js/auth.js) |
| 5 iconos nuevos (llave, enviar, correo confirmado, escudo con candado, entrar) → sprite de 33 | `Views/Shared/_Icons.cshtml` |

**El enlace de la cabecera cambia según la pantalla:** en *Iniciar sesión* ofrece "Crear cuenta"; en el resto, "Iniciar sesión".

## 3. Menos peso en estas pantallas

El layout de autenticación **ya no carga**: Bootstrap Icons (CDN), el JavaScript de Bootstrap, `site.css`, `ui.js` ni `jquery-validation` salvo en las vistas con formulario. Tampoco usa ningún `<i class="bi …">`: todos los iconos salen del sprite propio. Los scripts llevan el nonce de la CSP y no hay JavaScript en línea.

## 4. Defecto heredado corregido: mensajes de validación en inglés

Al probar los estados de error aparecía *"The Email field is required."* y *"The field Password must be a string or array type with a minimum length of '6'."*: `LoginViewModel` y `SignUpViewModel` no definían `ErrorMessage` (los demás modelos de autenticación sí). Ahora los mensajes están en español, con el mismo estilo que el resto, tanto en servidor como en la validación de cliente (`data-val-*`):

- *El correo electrónico es requerido* / *no es válido*
- *La contraseña es requerida* / *debe tener al menos 6 caracteres*
- *El nombre de usuario es requerido*

## 5. Verificación

- **26 rutas** de toda la aplicación responden bien tras el cambio; sin errores en el log.
- **Flujos probados con peticiones reales:** registro (redirige a *Iniciar sesión* con el aviso "Cuenta creada"), inicio de sesión correcto, inicio fallido (error de credenciales visible), validación de servidor por campo, recuperar contraseña, reenviar activación y enlace de restablecer sin token (redirige).
- **Estados capturados** en escritorio y móvil: normal, campos vacíos, credenciales incorrectas, registro inválido y aviso de éxito.
- **No verificado visualmente:** *Nueva contraseña* (`ResetPassword`), porque solo se abre con un enlace válido de Supabase, que el modo demo no genera. La vista compila y usa los mismos componentes que las demás.

## 6. Pendiente y notas

- **Fuera de esta oleada:** 404/Error y las páginas legales (oleada G) siguen en el layout general.
- **Fondo:** el velo oscurece la imagen para dar legibilidad; si se quiere más presencia, es un ajuste en `auth.css`.
- **Tarjeta sin "aceptas los Términos":** la propuesta lo incluía, pero la pantalla actual no lo tiene; no se añadió para no cambiar el contenido. Los enlaces legales están en el pie.
- **Siguiente:** oleada B (Inicio), que se beneficia de la carga progresiva del plan de optimización (O3).
