/* BookRoot · Pantallas de autenticación: mostrar / ocultar contraseña.
   Uso: <button type="button" class="fld__toggle" data-toggle-password="idDelCampo" aria-pressed="false" aria-label="Mostrar contraseña"> */
(function () {
  'use strict';
  document.addEventListener('click', function (e) {
    var btn = e.target.closest('[data-toggle-password]');
    if (!btn) return;
    var input = document.getElementById(btn.getAttribute('data-toggle-password'));
    if (!input) return;
    var show = input.type === 'password';
    input.type = show ? 'text' : 'password';
    btn.setAttribute('aria-pressed', String(show));
    btn.setAttribute('aria-label', show ? 'Ocultar contraseña' : 'Mostrar contraseña');
  });
})();
