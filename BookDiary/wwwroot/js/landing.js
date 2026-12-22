(function () {
  window.__lp = true;
  document.documentElement.classList.add('js');

  // Cabecera: sombra al hacer scroll
  var nav = document.querySelector('.sitebar');
  var onScroll = function () { nav.classList.toggle('is-scrolled', window.scrollY > 8); };
  onScroll(); window.addEventListener('scroll', onScroll, { passive: true });

  // Aparición suave de secciones
  var items = document.querySelectorAll('.reveal');
  if ('IntersectionObserver' in window) {
    var io = new IntersectionObserver(function (entries) {
      entries.forEach(function (e) { if (e.isIntersecting) { e.target.classList.add('in'); io.unobserve(e.target); } });
    }, { threshold: .15, rootMargin: '0px 0px -6% 0px' });
    items.forEach(function (el) { io.observe(el); });
  } else { items.forEach(function (el) { el.classList.add('in'); }); }

  // Hojas de otoño cayendo (generadas con valores deterministas)
  var palette = ['#b4471d', '#d9722b', '#e0a43a', '#8b2a2f', '#a8601f', '#6f7438'];
  function leaves(id, n) {
    var box = document.getElementById(id); if (!box) return;
    for (var i = 0; i < n; i++) {
      var s = 18 + ((i * 7) % 22);
      var el = document.createElement('span');
      el.className = 'leaf';
      el.style.cssText = '--x:' + ((i * 53 + 7) % 100) + '%;--s:' + s + 'px;--col:' + palette[i % palette.length] +
        ';--d:' + (14 + (i * 3) % 11) + 's;--delay:-' + ((i * 2.7) % 14).toFixed(1) + 's;--sw:' + (3 + (i % 4)) + 's;--rot:' + (240 + (i * 37) % 240) + 'deg';
      el.innerHTML = '<svg viewBox="0 0 24 24" aria-hidden="true"><use href="#leaf"/></svg>';
      box.appendChild(el);
    }
  }
  leaves('leaves-hero', 12);
  leaves('leaves-cta', 8);

  // Pausar / reanudar las animaciones decorativas (hojas). Se recuerda la elección.
  var toggle = document.getElementById('motion-toggle');
  if (toggle) {
    var root = document.documentElement;
    var sync = function () {
      var paused = root.classList.contains('motion-paused');
      toggle.setAttribute('aria-label', paused ? 'Reanudar animaciones decorativas' : 'Pausar animaciones decorativas');
    };
    sync();
    toggle.addEventListener('click', function () {
      var paused = root.classList.toggle('motion-paused');
      try { localStorage.setItem('lp-motion', paused ? 'paused' : 'on'); } catch (e) { }
      sync();
    });
  }
})();
