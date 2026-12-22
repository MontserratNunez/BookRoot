# Oleada F · Configuración, Editar perfil y Cambiar contraseña

Alcance: **solo visual**; no se tocan controladores ni modelos.

| Vista | Cambios |
|---|---|
| `User/Config` | Se elimina el `<style>`. Secciones «Seguridad y acceso» y «Zona de peligro» con `.setting-card`. El `confirm()` del navegador para borrar la cuenta pasa al diálogo `data-confirm` («¿Eliminar tu cuenta?», foco en «Cancelar»). Se mantienen los ids `ChangePassword`, `DeleteProfile` y `deleteAccountForm`. |
| `User/Edit` | Se elimina el `<style>` y el script que mostraba el resumen de validación (la clase `alert-danger` ya se oculta sola cuando está vacío). Campo de usuario con prefijo «@», textos de ayuda enlazados con `aria-describedby`. |
| `User/ChangePassword` | Formulario con candado y botón mostrar/ocultar (como en Restablecer contraseña) y `autocomplete="new-password"`. |

## Verificación
- Rutas de la oleada y principales del resto → 200; `fail:` en logs = 0.
- Flujo comprobado con la demo: editar biografía (302 y el texto aparece en el perfil); contraseñas distintas → mensaje «Las contraseñas no coinciden» en español en el campo.
- Capturas en `docs/v3/capturas-oleada-f/` (escritorio y móvil, incluido el diálogo de borrar cuenta).
- No verificado: borrado real de la cuenta desde el diálogo ni el cambio de contraseña contra Supabase (la demo no los ejecuta realmente).
