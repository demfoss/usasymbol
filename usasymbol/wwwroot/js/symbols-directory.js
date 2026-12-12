// /symbols: text search, group filter, A–Z / most-states sort (within each group).
(() => {
    const input = document.getElementById('sd-filter');
    const sort = document.getElementById('sd-sort');
    const sections = Array.from(document.querySelectorAll('[data-sd-section]'));
    const groupButtons = document.querySelectorAll('[data-sd-group]');
    const empty = document.querySelector('[data-sd-empty]');
    if (!input || !sections.length) return;
    let group = '';

    function apply() {
        const q = input.value.trim().toLowerCase();
        let shown = 0;
        sections.forEach((section) => {
            let inSection = 0;
            section.querySelectorAll('.sd-card').forEach((card) => {
                const hit = !q || card.dataset.sdName.includes(q);
                card.hidden = !hit;
                if (hit) inSection++;
            });
            section.hidden = inSection === 0 || (group && section.dataset.sdSection !== group);
            if (!section.hidden) shown += inSection;
        });
        if (empty) empty.hidden = shown > 0;
    }

    function reorder() {
        const byStates = sort.value === 'states';
        sections.forEach((section) => {
            const grid = section.querySelector('.sd-grid');
            Array.from(grid.children)
                .sort((a, b) => byStates
                    ? (Number(b.dataset.sdStates) - Number(a.dataset.sdStates)) || a.dataset.sdName.localeCompare(b.dataset.sdName)
                    : a.dataset.sdName.localeCompare(b.dataset.sdName))
                .forEach((card) => grid.appendChild(card));
        });
    }

    input.addEventListener('input', apply);
    sort.addEventListener('change', reorder);
    groupButtons.forEach((b) => b.addEventListener('click', () => {
        group = b.dataset.sdGroup;
        groupButtons.forEach((x) => x.setAttribute('aria-pressed', String(x === b)));
        apply();
    }));
})();
