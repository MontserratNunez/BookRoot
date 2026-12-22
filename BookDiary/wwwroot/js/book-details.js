/* Ficha de libro: diálogos nativos <dialog> (apertura aquí; cierre con data-dialog-close en ui.js). */
document.addEventListener('DOMContentLoaded', () => {
    const container = document.getElementById('bookDetailsContainer');
    if (!container) return;

    const currentBookWorkKey = container.dataset.bookKey;
    const currentBookTitle = container.dataset.bookTitle;
    const esc = window.BR.esc;
    const icon = name => `<svg class="icon" aria-hidden="true" focusable="false"><use href="#i-${name}"></use></svg>`;

    function getAntiforgeryToken() {
        return document.querySelector('input[name="__RequestVerificationToken"]')?.value || '';
    }

    function openDialog(id) {
        const dlg = document.getElementById(id);
        if (dlg && !dlg.open) dlg.showModal();
        return dlg;
    }

    // --- Finalizar lectura ---
    const ratingInput = document.getElementById('modalRating');
    const radios = document.querySelectorAll('#modalRate input[type="radio"]');

    function setRating(value) {
        ratingInput.value = value;
        radios.forEach(r => { r.checked = parseInt(r.value) === value; });
    }

    radios.forEach(r => r.addEventListener('change', () => { ratingInput.value = r.value; }));
    document.getElementById('btnClearRating')?.addEventListener('click', () => setRating(0));

    function abrirModalCompletado() {
        setRating(parseInt(ratingInput.value) || 0);
        openDialog('completadoModal');
    }

    // --- Listas ---
    function abrirModalListas() {
        openDialog('listasModal');
        const listContainer = document.getElementById('listasContainer');
        listContainer.innerHTML = BR.skeleton.region('Cargando listas…', BR.skeleton.list(3));

        fetch(`/List/GetMyListsJson?bookWorkKey=${encodeURIComponent(currentBookWorkKey)}`)
            .then(res => res.json())
            .then(data => {
                if (!data || data.length === 0) {
                    listContainer.innerHTML = BR.emptyState({ icon: 'list', title: 'Aún no tienes listas', text: 'Crea una lista para agrupar libros por tema o por estado de ánimo.', href: '/List/Create', label: 'Crear mi primera lista' });
                    return;
                }

                let html = '<ul class="listpicks">';
                data.forEach(l => {
                    const actionClass = l.hasBook ? 'js-ask-remove-list is-in' : 'js-add-to-list';
                    const state = l.hasBook ? 'Está en esta lista; pulsa para quitarlo' : 'Pulsa para añadirlo';
                    html += `
                        <li><button type="button" class="listpick ${actionClass}" data-id="${esc(l.id)}" data-name="${esc(l.listName)}">
                            <span>${esc(l.listName)}<span class="sr-only"> · ${state}</span></span>
                            ${l.hasBook ? icon('check') : icon('plus')}
                        </button></li>`;
                });
                html += '</ul>';
                listContainer.innerHTML = html;
            })
            .catch(err => {
                console.error(err);
                listContainer.innerHTML = BR.errorState({ title: 'No pudimos cargar tus listas', retryClass: 'js-retry-listas' });
            });
    }

    function agregarALista(listId) {
        const form = document.createElement('form');
        form.method = 'POST';
        form.action = '/List/AddBook';
        form.innerHTML = `
            <input type="hidden" name="__RequestVerificationToken" value="${esc(getAntiforgeryToken())}" />
            <input type="hidden" name="listId" value="${esc(listId)}" />
            <input type="hidden" name="bookWorkKey" value="${esc(currentBookWorkKey)}" />
            <input type="hidden" name="returnBookKey" value="${esc(currentBookWorkKey)}" />
        `;
        document.body.appendChild(form);
        form.submit();
    }

    function pedirConfirmacionQuitarLista(listId, listName) {
        document.getElementById('quitarListaId').value = listId;
        document.getElementById('quitarDeListaMensaje').innerHTML = `¿Quitar este libro de la lista <strong>${esc(listName)}</strong>?`;
        document.getElementById('quitarDeListaForm').action = '/List/RemoveBook';
        openDialog('quitarDeListaModal');
    }

    // --- Favoritos ---
    function abrirModalFavoritos() {
        openDialog('favoritosModal');
        const slotsContainer = document.getElementById('favoritosSlots');
        slotsContainer.innerHTML = BR.skeleton.region('Cargando tus favoritos…', BR.skeleton.slots());

        fetch(`/User/GetTopFourJson`)
            .then(res => res.json())
            .then(data => {
                while (data.length < 4) data.push(null);

                let html = '<ul class="favslots">';
                data.forEach((book, i) => {
                    if (book) {
                        const cover = book.coverUrl
                            ? `<img class="cover-img" src="${esc(book.coverUrl)}" alt="" loading="lazy" />`
                            : `<div class="cover cover--${window.BR.coverVariant(book.title)}" aria-hidden="true"><div class="cover__title">${esc(book.title)}</div></div>`;
                        html += `
                            <li><button type="button" class="favslot js-ask-replace" data-slot="${i}" data-title="${esc(book.title)}">
                                ${cover}
                                <span class="favslot__name">${i + 1}. ${esc(book.title)}</span>
                                <span class="favslot__act">Reemplazar</span>
                            </button></li>`;
                    } else {
                        html += `
                            <li><button type="button" class="favslot js-add-to-slot" data-slot="${i}">
                                <span class="favslot__empty">${icon('plus')}</span>
                                <span class="favslot__name">Posición ${i + 1}</span>
                                <span class="favslot__act">Agregar aquí</span>
                            </button></li>`;
                    }
                });
                html += '</ul>';
                slotsContainer.innerHTML = html;
            })
            .catch(err => {
                console.error(err);
                slotsContainer.innerHTML = BR.errorState({ title: 'No pudimos cargar tus favoritos', retryClass: 'js-retry-favoritos' });
            });
    }

    function agregarEnSlot(slotIndex) {
        const form = document.createElement('form');
        form.method = 'POST';
        form.action = '/User/AddToFavorites';
        form.innerHTML = `
            <input type="hidden" name="__RequestVerificationToken" value="${esc(getAntiforgeryToken())}" />
            <input type="hidden" name="bookWorkKey" value="${esc(currentBookWorkKey)}" />
            <input type="hidden" name="slotIndex" value="${esc(slotIndex)}" />
            <input type="hidden" name="returnBookKey" value="${esc(currentBookWorkKey)}" />
        `;
        document.body.appendChild(form);
        form.submit();
    }

    function pedirConfirmacionReemplazar(slotIndex, slotTitle) {
        document.getElementById('reemplazarFavSlot').value = slotIndex;
        document.getElementById('reemplazarFavMensaje').innerHTML =
            `¿Reemplazar <strong>${esc(slotTitle)}</strong> con <strong>${esc(currentBookTitle)}</strong> en esta posición?`;
        openDialog('reemplazarFavModal');
    }

    // --- Delegación de eventos (compatible con CSP) ---
    document.addEventListener('click', (e) => {
        if (e.target.closest('.js-open-modal-completado')) abrirModalCompletado();
        if (e.target.closest('.js-open-modal-listas')) abrirModalListas();
        if (e.target.closest('.js-open-modal-favoritos')) abrirModalFavoritos();
        if (e.target.closest('.js-open-modal-quitar-favorito')) openDialog('quitarFavModal');

        if (e.target.closest('.js-retry-listas')) abrirModalListas();
        if (e.target.closest('.js-retry-favoritos')) abrirModalFavoritos();

        const addListBtn = e.target.closest('.js-add-to-list');
        if (addListBtn) agregarALista(addListBtn.dataset.id);

        const removeListBtn = e.target.closest('.js-ask-remove-list');
        if (removeListBtn) pedirConfirmacionQuitarLista(removeListBtn.dataset.id, removeListBtn.dataset.name);

        const addSlotBtn = e.target.closest('.js-add-to-slot');
        if (addSlotBtn) agregarEnSlot(addSlotBtn.dataset.slot);

        const replaceSlotBtn = e.target.closest('.js-ask-replace');
        if (replaceSlotBtn) pedirConfirmacionReemplazar(replaceSlotBtn.dataset.slot, replaceSlotBtn.dataset.title);
    });
});
