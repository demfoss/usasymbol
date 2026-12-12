// Home page: ranking-colored tile map, state preview card, hero search shortcut, compare form.
(() => {
    const map = document.querySelector('.hh-map');
    const statesForm = document.querySelector('.hh-search');
    const states = statesForm ? JSON.parse(statesForm.dataset.states || '{}') : {};

    // Hero search: a state name (or postal code) goes straight to the state guide, anything else to rankings search.
    if (statesForm) {
        statesForm.addEventListener('submit', (event) => {
            const q = statesForm.q.value.trim().toLowerCase();
            if (!q) { event.preventDefault(); return; }
            const hit = Object.entries(states).find(([abbr, s]) => s.n.toLowerCase() === q || abbr.toLowerCase() === q);
            if (hit) { event.preventDefault(); window.location.href = `/states/${hit[1].s}`; }
        });
    }

    // Compare form: canonical pair URLs are alphabetical, so build that directly (no redirect hop).
    const compare = document.querySelector('[data-compare]');
    if (compare) {
        compare.addEventListener('submit', (event) => {
            event.preventDefault();
            const a = compare.a.value, b = compare.b.value;
            if (!a || !b) return;
            if (a === b) { compare.b.focus(); return; }
            const [x, y] = [a, b].sort();
            window.location.href = `/compare/${x}-vs-${y}`;
        });
    }

    if (!map) return;
    const metrics = JSON.parse(map.dataset.metrics || '[]');
    const card = document.querySelector('.hh-state');
    const field = (name) => card && card.querySelector(`[data-state="${name}"]`);
    const tabs = document.querySelectorAll('.hh-map-tabs [data-metric]');
    let metric = metrics[0] || null;
    let selected = map.querySelector('.is-selected')?.dataset.abbr || null;

    const level = (abbr) => {
        const r = metric && metric.ranks[abbr];
        return r ? 5 - Math.min(4, Math.floor((r[0] - 1) * 5 / metric.total)) : 0;
    };

    function showState(abbr) {
        const s = states[abbr];
        if (!s || !card) return;
        selected = abbr;
        map.querySelector('.is-selected')?.classList.remove('is-selected');
        map.querySelector(`[data-abbr="${abbr}"]`)?.classList.add('is-selected');
        field('name').textContent = s.n;
        field('capital').textContent = `Capital: ${s.c}`;
        const r = metric && metric.ranks[abbr];
        field('rank').textContent = r ? ` · #${r[0]} of ${metric.total} in ${metric.label.toLowerCase()}${r[1] ? ` (${r[1]})` : ''}` : '';
        field('guide').href = `/states/${s.s}`;
        field('living').href = `/states/${s.s}/living`;
    }

    function setMetric(key) {
        metric = metrics.find((m) => m.key === key) || metric;
        if (!metric) return;
        tabs.forEach((t) => t.setAttribute('aria-selected', String(t.dataset.metric === metric.key)));
        map.querySelectorAll('.hh-tile').forEach((t) => { t.dataset.level = level(t.dataset.abbr); });
        const top = document.querySelector('[data-legend="top"]');
        const bottom = document.querySelector('[data-legend="bottom"]');
        if (top) top.textContent = metric.top;
        if (bottom) bottom.textContent = metric.bottom;
        const ranking = field('ranking');
        if (ranking) ranking.href = metric.url;
        if (selected) showState(selected);
    }

    tabs.forEach((t) => t.addEventListener('click', () => setMetric(t.dataset.metric)));

    // Hover/focus previews a state; the tile itself stays a normal link to the state guide.
    const preview = (event) => {
        const tile = event.target.closest('.hh-tile');
        if (tile && tile.dataset.abbr !== selected) showState(tile.dataset.abbr);
    };
    map.addEventListener('pointerover', preview);
    map.addEventListener('focusin', preview);
})();
