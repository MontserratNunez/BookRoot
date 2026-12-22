/* BookRoot · Utilidades de interfaz (Fase V2)
   - Diálogos nativos:  <button data-dialog-open="id"> · <button data-dialog-close> dentro del <dialog class="dlg">
   - Avisos:            BR.toast('Texto', 'ok' | 'error' | 'info')                                            */
(function () {
  'use strict';

  document.addEventListener('click', function (e) {
    var opener = e.target.closest('[data-dialog-open]');
    if (opener) {
      var dlg = document.getElementById(opener.getAttribute('data-dialog-open'));
      if (dlg && typeof dlg.showModal === 'function') { e.preventDefault(); dlg.showModal(); }
      return;
    }
    var closer = e.target.closest('[data-dialog-close]');
    if (closer) {
      var parent = closer.closest('dialog');
      if (parent) parent.close();
      return;
    }
    // Clic en el fondo oscuro: el objetivo es el propio <dialog>
    if (e.target.tagName === 'DIALOG' && e.target.classList.contains('dlg')) e.target.close();
  });

  var region;
  function getRegion() {
    if (!region) {
      region = document.createElement('div');
      region.className = 'toasts';
      region.setAttribute('role', 'status');
      region.setAttribute('aria-live', 'polite');
      document.body.appendChild(region);
    }
    return region;
  }

  window.BR = window.BR || {};
  window.BR.toast = function (message, type) {
    var t = document.createElement('div');
    t.className = 'toast-br toast-br--' + (type || 'info');
    t.textContent = message;
    getRegion().appendChild(t);
    setTimeout(function () {
      t.classList.add('is-leaving');
      setTimeout(function () { t.remove(); }, 300);
    }, 5000);
  };
})();

/* Selector con icono (<select data-icon-select>): copia el valor a data-value para que el CSS pinte el icono
   correspondiente cuando falta espacio. Sigue siendo un select nativo (teclado, lectores y lista con nombres). */
(function () {
  'use strict';
  document.querySelectorAll('select[data-icon-select]').forEach(function (s) {
    var sync = function () { s.setAttribute('data-value', s.value); };
    sync();
    s.addEventListener('change', sync);
  });
})();

/* Confirmación de acciones destructivas: <form data-confirm="¿Seguro…?" data-confirm-title="Título" data-confirm-label="Eliminar">
   Abre un <dialog class="dlg dlg--danger"> con el foco en «Cancelar»; solo envía el formulario si se confirma. */
(function () {
  'use strict';
  var dlg, pending;

  function build() {
    dlg = document.createElement('dialog');
    dlg.className = 'dlg dlg--danger';
    dlg.setAttribute('aria-labelledby', 'br-confirm-title');
    dlg.innerHTML =
      '<div class="dlg__head"><h2 id="br-confirm-title"></h2><p id="br-confirm-text"></p></div>' +
      '<div class="dlg__foot"><button type="button" class="btn btn-outline-primary" data-confirm-cancel autofocus>Cancelar</button>' +
      '<button type="button" class="btn btn-danger" data-confirm-ok></button></div>';
    document.body.appendChild(dlg);
    dlg.addEventListener('click', function (e) {
      if (e.target === dlg || e.target.closest('[data-confirm-cancel]')) { pending = null; dlg.close(); }
      else if (e.target.closest('[data-confirm-ok]')) {
        var f = pending; pending = null; dlg.close();
        if (f) { if (window.BR && window.BR.setLoading) window.BR.setLoading(f); HTMLFormElement.prototype.submit.call(f); }   // submit() no vuelve a lanzar el evento
      }
    });
  }

  document.addEventListener('submit', function (e) {
    var form = e.target;
    if (!form.matches || !form.matches('form[data-confirm]') || typeof HTMLDialogElement === 'undefined') return;
    e.preventDefault();
    if (!dlg) build();
    pending = form;
    dlg.querySelector('#br-confirm-title').textContent = form.getAttribute('data-confirm-title') || 'Confirmar acción';
    dlg.querySelector('#br-confirm-text').textContent = form.getAttribute('data-confirm');
    dlg.querySelector('[data-confirm-ok]').textContent = form.getAttribute('data-confirm-label') || 'Eliminar';
    dlg.showModal();
  });
})();

/* Utilidades compartidas para plantillas JS */
(function () {
  'use strict';
  window.BR = window.BR || {};
  window.BR.esc = function (s) {
    return String(s == null ? '' : s).replace(/[&<>"']/g, function (ch) { return { '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;', "'": '&#39;' }[ch]; });
  };
  var V = ['wine', 'rust', 'plum', 'moss', 'brown', 'ochre'];
  // Mismo cálculo que BookCoverTagHelper.PickVariant: el mismo título da siempre el mismo color.
  window.BR.coverVariant = function (title) {
    var sum = 0, s = String(title == null ? '' : title);
    for (var i = 0; i < s.length; i++) sum += s.charCodeAt(i);
    return V[sum % V.length];
  };
})();

/* ===========================================================================
   V4 · Estados y microinteracciones
   =========================================================================== */
(function () {
  'use strict';
  window.BR = window.BR || {};
  var esc = window.BR.esc;
  var icon = function (n) { return '<svg class="icon" aria-hidden="true" focusable="false"><use href="#i-' + n + '"></use></svg>'; };

  /* ── Plantillas de estado para vistas que cargan datos por JS ── */
  window.BR.skeleton = {
    covers: function (n) {                       // rejilla Top 4 / portadas
      var h = '<ol class="top4" aria-hidden="true" style="list-style:none;padding:0;margin:0">';
      for (var i = 0; i < (n || 4); i++) h += '<li class="skel-stack"><div class="skeleton skeleton--cover"></div><div class="skeleton skeleton--text skeleton--w80"></div></li>';
      return h + '</ol>';
    },
    medals: function (n) {
      var h = '<div class="skel-medals" aria-hidden="true">';
      for (var i = 0; i < (n || 3); i++) h += '<div><div class="skeleton skeleton--medal"></div><div class="skeleton skeleton--text skeleton--w80"></div></div>';
      return h + '</div>';
    },
    rows: function (n) {
      var h = '<div class="skel-rows" aria-hidden="true">';
      for (var i = 0; i < (n || 3); i++) h += '<div class="skeleton skeleton--row"></div>';
      return h + '</div>';
    },
    list: function (n) {
      var h = '<div class="skel-list" aria-hidden="true">';
      for (var i = 0; i < (n || 3); i++) h += '<div class="skeleton skeleton--row"></div>';
      return h + '</div>';
    },
    slots: function () {
      var h = '<div class="skel-slots" aria-hidden="true">';
      for (var i = 0; i < 4; i++) h += '<div class="skel-stack"><div class="skeleton skeleton--cover"></div><div class="skeleton skeleton--text"></div></div>';
      return h + '</div>';
    },
    /* Región con aviso para lectores de pantalla + esqueleto */
    region: function (label, inner) { return '<div role="status" aria-busy="true"><span class="sr-only">' + esc(label) + '</span>' + inner + '</div>'; }
  };

  /* Vacío con guía: { icon, title, text, href, label } */
  window.BR.emptyState = function (o) {
    return '<div class="empty">' + icon(o.icon || 'inbox') +
      '<div class="empty__title">' + esc(o.title) + '</div>' +
      (o.text ? '<p>' + esc(o.text) + '</p>' : '') +
      (o.href ? '<a class="btn btn-primary btn-sm" href="' + esc(o.href) + '">' + esc(o.label || 'Continuar') + '</a>' : '') +
      '</div>';
  };

  /* Error con reintento: { title, hint, retryClass, data } (data → atributos data-*) */
  window.BR.errorState = function (o) {
    var attrs = '';
    Object.keys(o.data || {}).forEach(function (k) { attrs += ' data-' + k + '="' + esc(o.data[k]) + '"'; });
    return '<div class="errorbox" role="alert">' + icon('alert') +
      '<div class="errorbox__text"><span class="errorbox__title">' + esc(o.title) + '</span>' +
      '<span class="errorbox__hint">' + esc(o.hint || 'Revisa tu conexión e inténtalo de nuevo.') + '</span></div>' +
      '<button type="button" class="btn btn-outline-danger btn-sm ' + esc(o.retryClass) + '"' + attrs + '>' + icon('refresh') + 'Reintentar</button></div>';
  };

  /* ── Botón «enviando»: evita dobles envíos y da respuesta inmediata ── */
  function setLoading(form, submitter) {
    if (form.dataset.submitting === '1') return;
    form.dataset.submitting = '1';
    form.setAttribute('aria-busy', 'true');
    var btn = submitter || form.querySelector('[type="submit"]');
    if (btn) { btn.classList.add('is-loading'); btn.setAttribute('aria-disabled', 'true'); }
  }
  window.BR.setLoading = setLoading;
  document.addEventListener('submit', function (e) {
    var f = e.target;
    if (e.defaultPrevented || !f.matches || f.hasAttribute('data-no-loading') || (f.method || '').toLowerCase() !== 'post') return;
    if (f.dataset.submitting === '1') { e.preventDefault(); return; }
    setLoading(f, e.submitter);
  });
  window.addEventListener('pageshow', function () {            // volver atrás (caché) no debe dejar botones girando
    document.querySelectorAll('form[data-submitting]').forEach(function (f) {
      delete f.dataset.submitting; f.removeAttribute('aria-busy');
      f.querySelectorAll('.is-loading').forEach(function (b) { b.classList.remove('is-loading'); b.removeAttribute('aria-disabled'); });
    });
  });

  /* ── Preferencia de movimiento (compartida con la landing) ── */
  function motionPaused() { return document.documentElement.classList.contains('motion-paused'); }
  function reducedMotion() { return window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches; }
  window.BR.motionAllowed = function () { return !motionPaused() && !reducedMotion(); };

  document.addEventListener('click', function (e) {
    var t = e.target.closest('[data-motion-toggle]');
    if (!t) return;
    var paused = document.documentElement.classList.toggle('motion-paused');
    try { localStorage.setItem('lp-motion', paused ? 'paused' : 'on'); } catch (x) { }
    t.textContent = paused ? 'Activar animaciones decorativas' : 'Pausar animaciones decorativas';
    t.setAttribute('aria-pressed', String(paused));
  });
  document.querySelectorAll('[data-motion-toggle]').forEach(function (t) {
    var p = motionPaused();
    t.textContent = p ? 'Activar animaciones decorativas' : 'Pausar animaciones decorativas';
    t.setAttribute('aria-pressed', String(p));
  });

  /* ── Celebración: hojas de otoño unos segundos. Respeta pausa y «reducir movimiento». ── */
  var LEAF = '<svg viewBox="0 0 24 24" aria-hidden="true"><path d="M12 1.5c5.6 3.6 8.4 9.6 5.4 15.2-1.2 2.2-3 3.8-5.4 5.8-2.4-2-4.2-3.6-5.4-5.8C3.6 11.1 6.4 5.1 12 1.5z" fill="currentColor"/><path d="M12 5v17M12 11l3.4-2.6M12 15l-3.6-2.4" stroke="rgba(43,24,16,.35)" stroke-width="1" fill="none" stroke-linecap="round"/></svg>';
  var PAL = ['#b4471d', '#d9722b', '#e0a43a', '#8b2a2f', '#a8601f', '#6f7438'];
  window.BR.celebrate = function () {
    if (!window.BR.motionAllowed()) return false;
    var box = document.createElement('div');
    box.className = 'celebrate';
    box.setAttribute('aria-hidden', 'true');
    for (var i = 0; i < 18; i++) {
      var el = document.createElement('span');
      el.className = 'cleaf';
      el.style.setProperty('--x', ((i * 37) % 100) + '%');
      el.style.setProperty('--s', (20 + (i * 7) % 22) + 'px');
      el.style.setProperty('--d', (2.8 + (i % 5) * .35) + 's');
      el.style.setProperty('--delay', ((i % 6) * .12) + 's');
      el.style.setProperty('--rot', (200 + (i * 53) % 260) + 'deg');
      el.style.setProperty('--sw', (1.8 + (i % 4) * .4) + 's');
      el.style.setProperty('--col', PAL[i % PAL.length]);
      el.innerHTML = LEAF;
      box.appendChild(el);
    }
    document.body.appendChild(box);
    setTimeout(function () { box.remove(); }, 4800);     // < 5 s: no requiere control (WCAG 2.2.2), pero se puede desactivar
    return true;
  };
  var c = document.body && document.body.getAttribute('data-celebrate');
  if (c) window.BR.celebrate();
})();
