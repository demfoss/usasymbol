// /states hub (White Cube): name/capital filter across grid + table + map, Grid/Table/Map switch,
// map hover/focus card. Sorting of the table is wc.js (data-wc-sort). Region chips are plain links (/states?region=…).
(() => {
    'use strict';
    const input = document.querySelector('[data-sh-filter]');
    const count = document.querySelector('[data-sh-count]');
    const empty = document.querySelector('[data-sh-empty]');
    const panels = Array.from(document.querySelectorAll('[data-sh-panel]'));
    const buttons = Array.from(document.querySelectorAll('[data-sh-view]'));
    const mapPanel = document.querySelector('[data-sh-panel="map"]');
    const tiles = mapPanel ? Array.from(mapPanel.querySelectorAll('a.wc-tm')) : [];
    let view = 'grid';

    function show(next) {
        view = next;
        buttons.forEach((b) => b.setAttribute('aria-pressed', String(b.dataset.shView === view)));
        panels.forEach((p) => { p.hidden = p.dataset.shPanel !== view; });
        apply();
        try { history.replaceState(null, '', location.pathname + location.search + (view === 'grid' ? '' : '#' + view)); } catch (e) { }
    }

    function setCount(states, dc) {
        if (!count) return;
        const region = count.dataset.region || '';
        let text = `Showing ${states} state${states === 1 ? '' : 's'}${region}`;
        if (dc && states) text += ' and D.C.';
        if (dc && !states) text = 'Showing Washington, D.C.';
        count.textContent = text;
    }

    function apply() {
        const q = (input && input.value || '').trim().toLowerCase();
        const panel = panels.find((p) => p.dataset.shPanel === view) || panels[0];
        let shown = 0, dcShown = false;
        document.querySelectorAll('[data-sh-item]').forEach((el) => {
            const ok = !q || (el.dataset.name || '').includes(q) || (el.dataset.capital || '').includes(q);
            el.hidden = !ok;
            if (!ok) return;
            if ('shDc' in el.dataset) { dcShown = true; return; }
            if (panel && panel.contains(el)) shown++;
        });
        let mapShown = 0;
        tiles.forEach((t) => {
            const name = (t.getAttribute('aria-label') || '').toLowerCase().split(':')[0];
            const on = !t.classList.contains('wc-tm--off');
            const hit = on && (!q || name.includes(q));
            t.classList.toggle('is-dim', !!q && !hit);
            if (hit) mapShown++;
        });
        if (view === 'map') { shown = mapShown; dcShown = false; }
        else if (view === 'table') dcShown = false;
        else dcShown = dcShown && !!count && count.dataset.dc === '1';
        setCount(shown, dcShown);
        if (empty) empty.hidden = shown > 0 || dcShown;
    }

    // Map card: hover or keyboard focus on a tile fills the card next to the map.
    if (mapPanel) {
        let data = {};
        try { data = JSON.parse(mapPanel.dataset.shStates || '{}'); } catch (e) { data = {}; }
        const q = (k) => mapPanel.querySelector(`[data-sh-card-${k}]`);
        const hint = mapPanel.querySelector('[data-sh-card-hint]');
        const body = q('body');
        let current = null;
        const fill = (tile) => {
            const code = (tile.textContent || '').trim();
            const s = data[code];
            if (!s || current === code) return;
            current = code;
            tiles.forEach((t) => t.classList.toggle('is-current', t === tile));
            q('name').textContent = s.n;
            q('capital').textContent = s.c || '—';
            q('region').textContent = s.r || '—';
            q('pop').textContent = s.p || '—';
            q('year').textContent = s.y || '—';
            const flag = q('flag');
            flag.src = s.f; flag.alt = `${s.n} flag`;
            const link = q('link');
            link.href = s.u;
            link.firstChild.textContent = `${s.n} symbols and facts`;
            if (hint) hint.hidden = true;
            body.hidden = false;
        };
        const onTile = (e) => { const t = e.target.closest('a.wc-tm'); if (t && !t.classList.contains('wc-tm--off')) fill(t); };
        mapPanel.addEventListener('pointerover', onTile);
        mapPanel.addEventListener('focusin', onTile);
    }

    buttons.forEach((b) => b.addEventListener('click', () => show(b.dataset.shView)));
    if (input) input.addEventListener('input', apply);
    const hash = location.hash.replace('#', '');
    if (hash === 'table' || hash === 'map') show(hash);
})();
