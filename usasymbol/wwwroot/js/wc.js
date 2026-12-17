/* White Cube shared component behaviour (stage 1). Loaded on every page, does nothing
   unless the markup is present. Docs: docs/design/whitecube-2026-12/COMPONENTS.md */
(function () {
    'use strict';

    function $all(sel, root) { return Array.prototype.slice.call((root || document).querySelectorAll(sel)); }
    function announce(el, text) { if (el) { el.textContent = ''; setTimeout(function () { el.textContent = text; }, 30); } }

    /* ---- Sortable table: <table class="wc-table" data-wc-sort> + <button class="wc-sort" data-type="num|text"> in <th> ---- */
    function cellValue(row, idx, type) {
        var cell = row.children[idx];
        if (!cell) return type === 'num' ? NaN : '';
        var raw = cell.getAttribute('data-v');
        if (raw === null || raw === '') raw = cell.textContent.trim();
        if (type === 'num') {
            var n = parseFloat(String(raw).replace(/[^0-9.\-]/g, ''));
            return isNaN(n) ? -Infinity : n;
        }
        return String(raw).toLowerCase();
    }

    function initSort(table) {
        var ths = $all('thead th', table);
        var live = document.getElementById(table.id + '-live');
        ths.forEach(function (th, idx) {
            var btn = th.querySelector('.wc-sort');
            if (!btn) return;
            btn.addEventListener('click', function () {
                var type = btn.getAttribute('data-type') || 'text';
                var cur = th.getAttribute('aria-sort');
                var dir = cur === 'ascending' ? 'descending' : cur === 'descending' ? 'ascending' : (type === 'num' ? 'descending' : 'ascending');
                var body = table.tBodies[0];
                var rows = $all(':scope > tr', body);
                rows.sort(function (a, b) {
                    var x = cellValue(a, idx, type), y = cellValue(b, idx, type);
                    var r = type === 'num' ? x - y : x.localeCompare(y);
                    return dir === 'ascending' ? r : -r;
                });
                rows.forEach(function (r) { body.appendChild(r); });
                ths.forEach(function (o) {
                    if (!o.querySelector('.wc-sort')) return;
                    o.setAttribute('aria-sort', o === th ? dir : 'none');
                    var arrow = o.querySelector('.wc-sort__arrow');
                    if (arrow) arrow.textContent = o === th ? (dir === 'ascending' ? '↑' : '↓') : '';
                });
                announce(live, 'Sorted by ' + btn.textContent.replace(/[↑↓]/g, '').trim() + ', ' + dir + '.');
            });
        });
    }

    /* ---- Table filter: <input data-wc-filter="tableId"> hides rows whose row header does not match ---- */
    function initFilter(input) {
        var table = document.getElementById(input.getAttribute('data-wc-filter'));
        if (!table) return;
        var live = document.getElementById(table.id + '-live');
        var unit = input.getAttribute('data-wc-unit') || 'states';
        input.addEventListener('input', function () {
            var q = input.value.trim().toLowerCase();
            var rows = $all('tbody > tr', table), shown = 0;
            rows.forEach(function (r) {
                var h = r.querySelector('th') || r.children[1] || r.children[0];
                var ok = !q || (h && h.textContent.toLowerCase().indexOf(q) !== -1);
                r.hidden = !ok;
                if (ok) shown++;
            });
            announce(live, q ? shown + ' of ' + rows.length + ' ' + unit + ' shown.' : 'All ' + rows.length + ' ' + unit + ' shown.');
        });
    }

    /* ---- Chip filter: <div class="wc-chips" data-wc-chips data-target="#list" data-count="#n"> ---- */
    function initChips(group) {
        var chips = $all('.wc-chip[aria-pressed]', group);
        var target = group.getAttribute('data-target') ? document.querySelector(group.getAttribute('data-target')) : null;
        var count = group.getAttribute('data-count') ? document.querySelector(group.getAttribute('data-count')) : null;
        chips.forEach(function (chip) {
            chip.addEventListener('click', function () {
                chips.forEach(function (c) { c.setAttribute('aria-pressed', c === chip ? 'true' : 'false'); });
                var val = chip.getAttribute('data-value') || 'all';
                if (target) {
                    var n = 0;
                    $all('[data-wc-tags]', target).forEach(function (item) {
                        var tags = ' ' + item.getAttribute('data-wc-tags') + ' ';
                        var ok = val === 'all' || tags.indexOf(' ' + val + ' ') !== -1;
                        item.hidden = !ok;
                        if (ok) n++;
                    });
                    if (count) count.textContent = n;
                }
                group.dispatchEvent(new CustomEvent('wc:chip', { bubbles: true, detail: { value: val } }));
            });
        });
    }

    /* ---- Geo map legend: highlight one group ---- */
    function initMap(map) {
        var bins = {};
        try { bins = JSON.parse(map.getAttribute('data-wc-bins') || '{}'); } catch (e) { return; }
        var btns = $all('.wc-legend__btn', map);
        var live = map.querySelector('.wc-map__live');
        btns.forEach(function (btn) {
            btn.addEventListener('click', function () {
                var on = btn.getAttribute('aria-pressed') !== 'true';
                var bin = on ? btn.getAttribute('data-bin') : null;
                btns.forEach(function (b) { b.setAttribute('aria-pressed', b === btn && on ? 'true' : 'false'); });
                Object.keys(bins).forEach(function (code) {
                    var dim = bin !== null && String(bins[code]) !== bin;
                    var lc = code.toLowerCase();
                    $all('.state .' + lc + ', text[data-c="' + code + '"], [data-c="' + code + '"].wc-smallkey__t', map)
                        .forEach(function (el) { el.classList.toggle('is-dim', dim); });
                });
                announce(live, on ? btn.querySelector('.wc-legend__label').textContent + ' group highlighted.' : 'All groups shown.');
            });
        });
    }

    /* ---- Geo map popover (_WcGeoMap with Entries): hover/focus previews a state, click/tap/Enter pins
       the .wc-mappop card (links to the entry and the state), Esc / outside click / close button hide it. ---- */
    function initMapPop(map) {
        var data = {};
        try { data = JSON.parse(map.querySelector('[data-wc-popdata]').textContent); } catch (e) { return; }
        var pop = map.querySelector('.wc-mappop');
        if (!pop) return;
        var live = map.querySelector('[data-wc-poplive]');
        var svg = map.querySelector('.wc-map__svg');
        var img = pop.querySelector('img');
        var go = pop.querySelector('.wc-mappop__go'), st = pop.querySelector('.wc-mappop__st');
        var mq = window.matchMedia('(max-width: 760px)');
        var hoverable = window.matchMedia('(hover: hover)');
        var current = null, pinned = false, timer = 0, targets = [];

        function label(code) { var d = data[code]; return d ? d.s + ': ' + d.t + (d.d ? ', ' + d.d : '') : code; }
        function add(el, code) {
            if (!data[code]) return;
            el.setAttribute('tabindex', '0');
            el.setAttribute('role', 'button');
            el.setAttribute('aria-label', label(code));
            el.setAttribute('aria-haspopup', 'dialog');
            el.setAttribute('data-pop', code);
            targets.push(el);
        }
        if (svg) {
            svg.setAttribute('role', 'group');
            $all('.state path, .state circle', svg).forEach(function (el) {
                var c = (el.getAttribute('class') || '').split(/\s+/).filter(function (x) { return x.length === 2; })[0];
                if (c) add(el, c.toUpperCase());
            });
        }
        $all('.wc-smallkey__t[data-c]', map).forEach(function (el) { add(el, el.getAttribute('data-c')); });

        function mark(code) {
            targets.forEach(function (t) { t.classList.toggle('is-active', t.getAttribute('data-pop') === code); });
            var p = code && svg ? svg.querySelector('.state [data-pop="' + code + '"]') : null;
            if (p && p.parentNode) p.parentNode.appendChild(p); // outline drawn above the neighbours
        }
        function place(el) {
            if (mq.matches) { pop.style.left = ''; pop.style.top = ''; return; }
            var s = map.getBoundingClientRect(), r = el.getBoundingClientRect();
            var w = pop.offsetWidth, h = pop.offsetHeight;
            var x = r.right - s.left + 12, y = r.top - s.top + r.height / 2 - h / 2;
            if (x + w > s.width) x = r.left - s.left - w - 12;
            if (x < 0) x = Math.max(0, Math.min(s.width - w, r.left - s.left + r.width / 2 - w / 2));
            pop.style.left = Math.round(x) + 'px';
            pop.style.top = Math.round(Math.max(0, Math.min(y, s.height - h))) + 'px';
        }
        function show(el, pin) {
            clearTimeout(timer);
            var code = el.getAttribute('data-pop'), d = data[code];
            if (!d || (pinned && !pin)) return;
            pinned = !!pin;
            current = code;
            pop.querySelector('.wc-mappop__state [data-v]').textContent = d.s;
            pop.querySelector('.wc-mappop__title').textContent = d.t;
            var sub = pop.querySelector('.wc-mappop__sub');
            sub.querySelector('[data-v]').textContent = d.d; sub.hidden = !d.d;
            img.hidden = !d.i;
            if (d.i) img.src = d.i; else img.removeAttribute('src');
            go.hidden = !d.u; go.href = d.u || '#'; go.textContent = d.l || 'Read more';
            st.hidden = !d.su || d.su === d.u; st.href = d.su || '#'; st.textContent = 'All ' + d.s + ' symbols';
            pop.classList.toggle('is-muted', !!d.m);
            pop.classList.toggle('is-pinned', pinned);
            pop.hidden = false;
            place(el);
            mark(code);
            if (pin) announce(live, label(code));
        }
        function hide() { pinned = false; current = null; pop.hidden = true; mark(null); }
        function later() { if (pinned) return; clearTimeout(timer); timer = setTimeout(function () { if (!pinned) hide(); }, 250); }

        targets.forEach(function (el) {
            el.addEventListener('mouseenter', function () { if (hoverable.matches) show(el, false); });
            el.addEventListener('mouseleave', later);
            el.addEventListener('focus', function () { if (!pinned) show(el, false); });
            el.addEventListener('blur', function (e) { if (!pop.contains(e.relatedTarget)) later(); });
            el.addEventListener('click', function (e) {
                e.preventDefault();
                e.stopPropagation();
                if (pinned && current === el.getAttribute('data-pop')) { hide(); return; }
                show(el, true);
            });
            el.addEventListener('keydown', function (e) {
                if (e.key === 'Enter' || e.key === ' ') {
                    e.preventDefault();
                    show(el, true);
                    if (!go.hidden) go.focus({ preventScroll: mq.matches ? false : true });
                }
            });
        });
        pop.addEventListener('mouseenter', function () { clearTimeout(timer); });
        pop.addEventListener('mouseleave', later);
        pop.addEventListener('click', function (e) { e.stopPropagation(); });
        pop.querySelector('.wc-mappop__close').addEventListener('click', function () {
            var code = current; hide();
            var t = targets.filter(function (x) { return x.getAttribute('data-pop') === code; })[0];
            if (t) t.focus({ preventScroll: true });
        });
        document.addEventListener('click', function () { if (!pop.hidden) hide(); });
        document.addEventListener('keydown', function (e) {
            if (e.key !== 'Escape' || pop.hidden) return;
            var code = current, inside = map.contains(document.activeElement);
            hide();
            var t = targets.filter(function (x) { return x.getAttribute('data-pop') === code; })[0];
            if (t && inside) t.focus({ preventScroll: true });
        });
    }

    /* ---- Copy buttons: <button data-wc-copy="#elementId"> ---- */
    function initCopy(btn) {
        btn.addEventListener('click', function () {
            var src = document.querySelector(btn.getAttribute('data-wc-copy'));
            if (!src || !navigator.clipboard) return;
            navigator.clipboard.writeText(src.textContent.replace(/\s+/g, ' ').trim()).then(function () {
                var label = btn.querySelector('span') || btn, old = label.textContent;
                label.textContent = 'Copied';
                setTimeout(function () { label.textContent = old; }, 1800);
            });
        });
    }

    /* ---- Cite: fill "Retrieved [today]" in the reader's locale-independent format ---- */
    function initToday(el) {
        var m = ['January','February','March','April','May','June','July','August','September','October','November','December'];
        var d = new Date();
        el.textContent = el.getAttribute('data-wc-today') === 'mla'
            ? d.getDate() + ' ' + m[d.getMonth()].slice(0, 3) + '. ' + d.getFullYear()
            : m[d.getMonth()] + ' ' + d.getDate() + ', ' + d.getFullYear();
    }

    function init() {
        $all('table.wc-table[data-wc-sort]').forEach(initSort);
        $all('input[data-wc-filter]').forEach(initFilter);
        $all('[data-wc-chips]').forEach(initChips);
        $all('.wc-map[data-wc-bins]').forEach(initMap);
        $all('.wc-map[data-wc-pop]').forEach(initMapPop);
        $all('[data-wc-copy]').forEach(initCopy);
        $all('[data-wc-today]').forEach(initToday);
    }

    if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', init);
    else init();
})();
