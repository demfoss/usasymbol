// Home page (White Cube): hero search routing + compare form.
(() => {
    'use strict';

    // Hero search. The site has no full-text search, so route the query:
    //   a state name or postal code          -> that state's page
    //   a state name + symbol word           -> that state's page (it lists every symbol)
    //   only a symbol word ("state birds")   -> the symbol list
    //   anything else                        -> the rankings directory search (/rankings?q=)
    const form = document.querySelector('[data-hm-search]');
    if (form) {
        let states = {};
        try { states = JSON.parse(form.dataset.states || '{}'); } catch (e) { states = {}; }
        const entries = Object.entries(states)
            .map(([abbr, s]) => ({ abbr: abbr.toLowerCase(), name: s.n.toLowerCase(), slug: s.s }))
            .sort((a, b) => b.name.length - a.name.length); // "west virginia" before "virginia"
        const symbolWords = [
            ['bird', 'birds'], ['flower', 'flowers'], ['tree', 'trees'], ['flag', 'flags'], ['seal', 'state-seals'],
            ['motto', 'mottos'], ['nickname', 'nicknames'], ['song', 'songs'], ['insect', 'insects'], ['dog', 'dogs'],
            ['fossil', 'fossils'], ['gemstone', 'gemstones'], ['gem', 'gemstones'], ['mineral', 'minerals'], ['rock', 'rocks'],
            ['beverage', 'beverages'], ['drink', 'beverages'], ['fruit', 'fruits'], ['pie', 'pies'], ['fish', 'fish'],
            ['reptile', 'reptiles'], ['amphibian', 'amphibians'], ['mammal', 'mammals'], ['horse', 'horses'], ['cat', 'cats'],
            ['dinosaur', 'dinosaurs'], ['butterfl', 'butterflies'], ['color', 'colors'], ['colour', 'colors'], ['dance', 'dances'],
            ['sport', 'sports'], ['coat of arms', 'coats-of-arms'], ['coats of arms', 'coats-of-arms'], ['license plate', 'license-plate-slogans']
        ];
        const isRankingQuery = (q) => /\bby state\b|\branking|\bper capita\b|\bmost\b|\bhighest\b|\blowest\b|\brate\b/.test(q);

        form.addEventListener('submit', (event) => {
            const q = (form.q.value || '').trim().toLowerCase().replace(/\s+/g, ' ');
            if (!q) { event.preventDefault(); form.q.focus(); return; }
            if (isRankingQuery(q)) return; // normal GET to /rankings?q=

            const exact = entries.find((s) => s.name === q || s.abbr === q || s.name === q.replace(/^state of /, ''));
            const inQuery = exact || entries.find((s) => new RegExp('(^|\\W)' + s.name.replace(/[.*+?^${}()|[\]\\]/g, '\\$&') + '(\\W|$)').test(q));
            const symbol = symbolWords.find(([word]) => new RegExp('(^|\\W)' + word).test(q));

            let target = null;
            if (inQuery) target = '/states/' + inQuery.slug;
            else if (symbol) target = '/symbols/' + symbol[1];
            if (target) { event.preventDefault(); window.location.href = target; }
        });
    }

    // Compare form: canonical pair URLs are alphabetical, so build that directly (no redirect hop).
    // Without JS the form falls back to GET /compare-states.
    const compare = document.querySelector('[data-hm-compare]');
    if (compare) {
        compare.addEventListener('submit', (event) => {
            const a = compare.a.value, b = compare.b.value;
            if (!a || !b) return;
            event.preventDefault();
            if (a === b) { compare.b.focus(); return; }
            const [x, y] = [a, b].sort();
            window.location.href = `/compare/${x}-vs-${y}`;
        });
    }
})();
