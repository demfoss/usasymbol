// /states: text filter, Cards/Table switch (remembered), sortable table.
(() => {
    const cards = document.querySelector('[data-sl-cards]');
    const tableWrap = document.querySelector('[data-sl-table]');
    if (!cards || !tableWrap) return;
    const input = document.getElementById('sl-filter');
    const count = document.querySelector('[data-sl-count]');
    const empty = document.querySelector('[data-sl-empty]');
    const buttons = document.querySelectorAll('[data-sl-view]');
    const tbody = tableWrap.querySelector('tbody');

    function filter() {
        const q = (input.value || '').trim().toLowerCase();
        let shown = 0;
        document.querySelectorAll('[data-sl-item]').forEach((el) => {
            const hit = !q || el.dataset.name.includes(q) || el.dataset.capital.includes(q);
            el.hidden = !hit;
            if (hit && el.closest('[data-sl-cards]')) shown++;
        });
        count.textContent = shown;
        empty.hidden = shown > 0;
    }
    input.addEventListener('input', filter);

    function setView(view) {
        const table = view === 'table';
        cards.hidden = table;
        tableWrap.hidden = !table;
        buttons.forEach((b) => b.setAttribute('aria-pressed', String(b.dataset.slView === view)));
        try { localStorage.setItem('usas.states.view', view); } catch (e) { }
    }
    buttons.forEach((b) => b.addEventListener('click', () => setView(b.dataset.slView)));
    try { if (localStorage.getItem('usas.states.view') === 'table') setView('table'); } catch (e) { }

    tableWrap.querySelectorAll('[data-sl-sort]').forEach((btn) => {
        btn.addEventListener('click', () => {
            const key = btn.dataset.slSort;
            const numeric = key === 'pop' || key === 'year';
            const dir = btn.dataset.dir === 'asc' ? 'desc' : 'asc';
            tableWrap.querySelectorAll('[data-sl-sort]').forEach((b) => b.removeAttribute('data-dir'));
            btn.dataset.dir = dir;
            const rows = Array.from(tbody.rows);
            rows.sort((a, b) => {
                const x = a.dataset[key] || '', y = b.dataset[key] || '';
                const c = numeric ? Number(x) - Number(y) : x.localeCompare(y);
                return dir === 'asc' ? c : -c;
            });
            rows.forEach((r) => tbody.appendChild(r));
        });
    });
})();
