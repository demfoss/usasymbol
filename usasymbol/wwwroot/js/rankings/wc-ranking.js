/* White Cube ranking page behaviour (Views/Rankings/Ranking.cshtml).
   Sorting, the state filter, chips and the numeric map legend are in wc.js; this file adds:
   history auto-submit, "Where does your state rank?", jump-to-row links, status chips -> map,
   and the client-side SVG map export. */
(function () {
    'use strict';

    function $all(sel, root) { return Array.prototype.slice.call((root || document).querySelectorAll(sel)); }
    var reduce = window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches;

    /* ---- History version select: submit on change ---- */
    $all('[data-rk-autosubmit]').forEach(function (sel) {
        if (sel.form) sel.form.classList.add('is-auto');   // "View data" stays only as the no-JS fallback
        sel.addEventListener('change', function () { if (sel.form) sel.form.requestSubmit ? sel.form.requestSubmit() : sel.form.submit(); });
    });

    /* ---- Jump to a table row (picker "See in table", takeaway state lists, small-state tiles) ---- */
    function showRow(slug) {
        var row = document.getElementById('row-' + slug);
        if (!row) return false;
        if (row.hidden) {
            var all = document.querySelector('[data-rk-status-chips] .wc-chip[data-value="all"]');
            if (all) all.click();
            $all('input[data-wc-filter]').forEach(function (input) {
                if (input.value) { input.value = ''; input.dispatchEvent(new Event('input')); }
            });
        }
        $all('tr.is-picked').forEach(function (r) { if (r !== row) r.classList.remove('is-picked'); });
        row.classList.add('is-picked');
        row.setAttribute('tabindex', '-1');
        row.scrollIntoView({ behavior: reduce ? 'auto' : 'smooth', block: 'center' });
        row.focus({ preventScroll: true });
        return true;
    }
    document.addEventListener('click', function (e) {
        var link = e.target.closest && e.target.closest('a[data-rk-row]');
        if (!link || e.ctrlKey || e.metaKey || e.shiftKey || e.altKey) return;
        var slug = link.getAttribute('data-rk-row');
        if (slug && showRow(slug)) e.preventDefault();
    });

    /* ---- Where does your state rank? ---- */
    $all('[data-rk-pick]').forEach(function (root) {
        var select = root.querySelector('[data-rk-select]');
        if (!select) return;
        var line = root.querySelector('[data-rk-line]');
        var empty = line.innerHTML;
        var ctx = root.querySelector('[data-rk-context]');
        var mark = root.querySelector('[data-rk-mark]');
        var actions = root.querySelector('[data-rk-actions]');
        var compare = root.querySelector('[data-rk-compare]');
        var guide = root.querySelector('[data-rk-guide]');
        var guideName = root.querySelector('[data-rk-guide-name]');
        var rowLink = root.querySelector('a[data-rk-row]');
        var share = root.querySelector('[data-rk-share]');
        var geo = root.querySelector('[data-rk-geo]');
        var total = select.options.length - 1;

        function text(tag, value) { var el = document.createElement(tag); el.textContent = value; return el; }

        function update() {
            var o = select.selectedOptions[0];
            var has = !!(o && o.value);
            actions.hidden = !has;
            if (mark) mark.hidden = !has;
            ctx.hidden = !has;
            $all('tr.is-picked').forEach(function (r) { r.classList.remove('is-picked'); });
            if (!has) { line.innerHTML = empty; $all('.rk-strip__dot.is-picked', root).forEach(function (d) { d.classList.remove('is-picked'); }); return; }
            line.textContent = '';
            line.appendChild(text('strong', o.dataset.statement));
            line.appendChild(document.createTextNode(' · ranked '));
            line.appendChild(text('strong', o.dataset.rank));
            line.appendChild(document.createTextNode(' of ' + total));
            // The line above already says "ranked N of 50": drop a context that only repeats it.
            var context = /^Ranked #\d+ of \d+ states\.$/.test(o.dataset.context || '') ? '' : o.dataset.context;
            ctx.textContent = o.dataset.typical === 'true'
                ? o.text + ' is the typical state, right at the median. ' + context
                : context;
            ctx.hidden = !ctx.textContent.trim();
            if (mark) {
                mark.style.left = o.dataset.position + '%';
                var ml = root.querySelector('[data-rk-marklabel]');
                var dotEl = root.querySelector('.rk-strip__dot[data-slug="' + o.value + '"]');
                if (ml) {
                    ml.textContent = o.text + ' ' + ((dotEl && dotEl.getAttribute('data-tip').split(' · ')[1]) || '');
                    // keep the label inside the strip
                    var pos = parseFloat(o.dataset.position);
                    ml.style.transform = pos < 12 ? 'translateX(-8px)' : pos > 88 ? 'translateX(calc(-100% + 8px))' : 'translateX(-50%)';
                }
            }
            $all('.rk-strip__dot', root).forEach(function (d) {
                var on = d.getAttribute('data-slug') === o.value;
                d.classList.toggle('is-picked', on);
                d.setAttribute('aria-pressed', on ? 'true' : 'false');
            });
            if (compare) {
                compare.hidden = !o.dataset.compareUrl;
                if (o.dataset.compareUrl) { compare.href = o.dataset.compareUrl; compare.textContent = 'Compare with ' + o.dataset.compareName; }
            }
            guide.href = '/states/' + o.value;
            guideName.textContent = o.text;
            rowLink.setAttribute('data-rk-row', o.value);
            rowLink.href = '#row-' + o.value;
            var row = document.getElementById('row-' + o.value);
            if (row) row.classList.add('is-picked');
        }

        select.addEventListener('change', function () {
            if (geo) geo.hidden = true;
            update();
            if (select.value) {
                history.replaceState(null, '', '#state-' + select.value);
                try { localStorage.setItem('usas.my.state', select.value); } catch (_) { }
            }
        });
        var hash = location.hash.match(/^#state-([a-z0-9-]+)$/);
        if (hash && $all('option', select).some(function (o) { return o.value === hash[1]; })) select.value = hash[1];
        window.addEventListener('pageshow', update);
        update();

        /* Strip: tooltip on hover / focus / tap, click or Enter picks the state, arrows move between dots. */
        var strip = root.querySelector('[data-rk-strip]');
        if (strip) {
            var track = strip.querySelector('.rk-strip__track');
            var tip = strip.querySelector('[data-rk-tip]');
            var dots = $all('.rk-strip__dot', strip);
            var showTip = function (dot) {
                dots.forEach(function (d) { d.classList.toggle('is-tip', d === dot); });
                if (!dot) { tip.hidden = true; return; }
                tip.textContent = dot.getAttribute('data-tip');
                tip.hidden = false;
                var w = track.clientWidth, tw = tip.offsetWidth, x = dot.offsetLeft;
                tip.style.left = Math.max(-8, Math.min(w - tw + 8, x - tw / 2)) + 'px';
            };
            dots.forEach(function (dot, i) {
                dot.addEventListener('mouseenter', function () { showTip(dot); });
                dot.addEventListener('mouseleave', function () { showTip(null); });
                dot.addEventListener('focus', function () { showTip(dot); });
                dot.addEventListener('blur', function () { showTip(null); });
                dot.addEventListener('click', function () {
                    select.value = dot.getAttribute('data-slug');
                    select.dispatchEvent(new Event('change'));
                    showTip(dot);
                });
                dot.addEventListener('keydown', function (e) {
                    var next = null;
                    if (e.key === 'ArrowRight' || e.key === 'ArrowUp') next = dots[Math.min(dots.length - 1, i + 1)];
                    else if (e.key === 'ArrowLeft' || e.key === 'ArrowDown') next = dots[Math.max(0, i - 1)];
                    else if (e.key === 'Home') next = dots[0];
                    else if (e.key === 'End') next = dots[dots.length - 1];
                    else if (e.key === 'Escape') { showTip(null); return; }
                    if (!next) return;
                    e.preventDefault();
                    dots.forEach(function (d) { d.tabIndex = d === next ? 0 : -1; });
                    next.focus();
                });
            });
            select.addEventListener('change', function () {
                var picked = strip.querySelector('.rk-strip__dot[data-slug="' + select.value + '"]');
                if (picked) dots.forEach(function (d) { d.tabIndex = d === picked ? 0 : -1; });
            });
        }

        share && share.addEventListener('click', function () {
            var o = select.selectedOptions[0];
            if (!o || !o.value) return;
            var url = location.origin + location.pathname + '#state-' + o.value;
            var msg = o.dataset.statement + '.';
            var label = share.querySelector('span');
            if (navigator.share) { navigator.share({ title: document.title, text: msg, url: url }).catch(function () { }); return; }
            if (navigator.clipboard) navigator.clipboard.writeText(msg + ' ' + url).then(function () {
                label.textContent = 'Link copied';
                setTimeout(function () { label.textContent = 'Share'; }, 1800);
            });
        });

        // Visitor's state from the CDN (U.S. visitors), else the state picked on another ranking, else the typical state.
        function fallback() {
            if (select.value) return;
            var saved = '';
            try { saved = localStorage.getItem('usas.my.state') || ''; } catch (_) { }
            var opts = $all('option', select);
            var pick = opts.filter(function (o) { return saved && o.value === saved; })[0] || opts.filter(function (o) { return o.dataset.typical === 'true'; })[0];
            if (pick) { select.value = pick.value; update(); }
        }
        (function preselect() {
            if (select.value) return;
            var forced = new URLSearchParams(location.search).get('geo');
            var postal = null;
            try { if (!forced) postal = sessionStorage.getItem('kt-visitor-postal'); } catch (_) { }
            var done = function (p) {
                if (select.value) return;
                var match = p && $all('option', select).filter(function (o) { return o.dataset.postal === p; })[0];
                if (!match) { fallback(); return; }
                select.value = match.value;
                update();
                if (geo) geo.hidden = false;
            };
            if (postal !== null) { done(postal); return; }
            fetch('/api/visitor/state' + (forced ? '?debug=' + encodeURIComponent(forced) : ''), { credentials: 'same-origin' })
                .then(function (r) { return r.ok ? r.json() : {}; })
                .then(function (j) { var p = (j && j.postal) || ''; try { if (!forced) sessionStorage.setItem('kt-visitor-postal', p); } catch (_) { } done(p); })
                .catch(function () { done(''); });
        })();
    });

    /* ---- Status chips (hero) also filter the map: other statuses fade out ---- */
    var statusMap = document.querySelector('.rk-map[data-rk-status]');
    var chipGroup = document.querySelector('[data-rk-status-chips]');
    if (statusMap && chipGroup) {
        var statusOf = {};
        try { statusOf = JSON.parse(statusMap.getAttribute('data-rk-status') || '{}'); } catch (_) { }
        chipGroup.addEventListener('wc:chip', function (e) {
            var value = e.detail && e.detail.value;
            Object.keys(statusOf).forEach(function (code) {
                var dim = value && value !== 'all' && statusOf[code] !== value;
                var lc = code.toLowerCase();
                $all('.state .' + lc + ', text[data-c="' + code + '"], .rk-o-' + lc + ', .rk-smalltile[data-c="' + code + '"]', statusMap)
                    .forEach(function (el) { el.classList.toggle('is-dim', !!dim); });
            });
        });
    }

    /* ---- Map: hover tooltip + click / tap / Enter popover (state, value, rank, links) ----
       Same look as the symbol maps (.wc-mappop). Data: data-rk-pop on the map section (_WcRankMap). */
    $all('.rk-map[data-rk-pop]').forEach(function (map) {
        var data = {};
        try { data = JSON.parse(map.getAttribute('data-rk-pop') || '{}'); } catch (_) { return; }
        var svg = map.querySelector('svg.wc-map__svg');
        var fig = map.querySelector('.wc-map__body') || map;
        if (!svg) return;
        var metric = map.getAttribute('data-rk-metric') || '';
        var tableHref = map.getAttribute('data-rk-table') || '#ranking-table';
        var codeOf = function (el) {
            var c = el.getAttribute('data-c');
            if (c) return c.toUpperCase();
            var cls = (el.getAttribute('class') || '').split(/\s+/)[0];
            return cls && cls.length === 2 ? cls.toUpperCase() : null;
        };
        var shapes = $all('.state path, .state circle', svg).filter(function (el) { var c = codeOf(el); return c && data[c]; });
        // Keyboard: one tab stop on the map; arrows move between states (A–Z), Enter / Space opens the popover.
        var order = Object.keys(data).sort(function (a, b) { return data[a].n.localeCompare(data[b].n); });
        var firstShape = {};
        shapes.forEach(function (el) {
            var c = codeOf(el);
            if (firstShape[c]) return;
            firstShape[c] = el;
            el.setAttribute('tabindex', '-1');
            el.setAttribute('role', 'button');
            el.setAttribute('aria-label', data[c].n + (data[c].v ? ', ' + data[c].v : '') + (data[c].r ? ', ' + data[c].r : ''));
        });
        if (order[0] && firstShape[order[0]]) firstShape[order[0]].setAttribute('tabindex', '0');

        var tip = document.createElement('div');
        tip.className = 'wc-maptip';
        tip.setAttribute('aria-hidden', 'true');
        tip.hidden = true;
        fig.style.position = 'relative';
        fig.appendChild(tip);
        var pop = null, popFor = null, opener = null;

        function line(d) { return (d.v ? d.v : 'No data') + (d.r ? ' · ' + d.r : ''); }
        function place(el, x, y) {
            var fr = fig.getBoundingClientRect();
            var w = el.offsetWidth, h = el.offsetHeight;
            var left = Math.max(4, Math.min(fr.width - w - 4, x - fr.left - w / 2));
            var top = y - fr.top - h - 14;
            if (top < 0) top = y - fr.top + 18;
            el.style.left = left + 'px';
            el.style.top = top + 'px';
        }
        function closePop(restore) {
            if (!pop) return;
            pop.remove(); pop = null; popFor = null;
            $all('.is-active', svg).forEach(function (e) { e.classList.remove('is-active'); });
            if (restore && opener && opener.focus) opener.focus();
        }
        function openPop(code, x, y, from) {
            var d = data[code];
            if (!d) return;
            closePop(false);
            tip.hidden = true;
            opener = from || null;
            popFor = code;
            pop = document.createElement('div');
            pop.className = 'wc-mappop';
            pop.setAttribute('role', 'dialog');
            pop.setAttribute('aria-label', d.n);
            var h = document.createElement('p'); h.className = 'wc-mappop__title'; h.textContent = d.n;
            var close = document.createElement('button');
            close.type = 'button'; close.className = 'wc-mappop__close'; close.setAttribute('aria-label', 'Close');
            close.innerHTML = '<i class="fa-solid fa-xmark" aria-hidden="true"></i>';
            close.addEventListener('click', function () { closePop(true); });
            var val = document.createElement('p'); val.className = 'wc-mappop__value';
            if (d.i) { var ic = document.createElement('i'); ic.className = 'fa-solid ' + d.i; ic.setAttribute('aria-hidden', 'true'); val.appendChild(ic); val.appendChild(document.createTextNode(' ')); }
            if (metric && d.v && !d.i) { var m = document.createElement('span'); m.className = 'wc-mappop__metric'; m.textContent = metric; val.appendChild(m); }
            var strong = document.createElement('strong'); strong.textContent = d.v || 'No data'; val.appendChild(strong);
            if (d.r) { var r = document.createElement('span'); r.className = 'wc-mappop__rank'; r.textContent = ' · ' + d.r; val.appendChild(r); }
            var links = document.createElement('div'); links.className = 'wc-mappop__links';
            var embed = document.body.classList.contains('rk-embed-page');
            function link(text, href, row) {
                var a = document.createElement('a'); a.textContent = text;
                // Inside the iframe embed, links open usasymbol.com in the top window.
                if (embed && href.charAt(0) === '/') { href = 'https://usasymbol.com' + href; a.target = '_top'; }
                a.href = href;
                if (row) a.setAttribute('data-rk-row', row);
                links.appendChild(a); return a;
            }
            if (document.getElementById('row-' + d.s)) link('Ranking row ↓', '#row-' + d.s, d.s).addEventListener('click', function () { closePop(false); });
            link(d.n + ' guide →', '/states/' + d.s);
            link('Compare with… →', d.c || '/compare-states');
            pop.appendChild(close); pop.appendChild(h); pop.appendChild(val); pop.appendChild(links);
            fig.appendChild(pop);
            place(pop, x, y);
            $all('.state .' + code.toLowerCase(), svg).forEach(function (e) { e.classList.add('is-active'); });
            close.focus({ preventScroll: true });
        }
        function center(el) { var r = el.getBoundingClientRect(); return { x: r.left + r.width / 2, y: r.top + r.height / 2 }; }

        var hoverable = window.matchMedia && window.matchMedia('(hover: hover)').matches;
        shapes.forEach(function (el) {
            var code = codeOf(el);
            if (hoverable) {
                el.addEventListener('mousemove', function (e) {
                    if (pop) return;
                    var d = data[code];
                    tip.innerHTML = '';
                    var b = document.createElement('strong'); b.textContent = d.n; tip.appendChild(b);
                    tip.appendChild(document.createTextNode(' ' + line(d)));
                    tip.hidden = false;
                    place(tip, e.clientX, e.clientY);
                });
                el.addEventListener('mouseleave', function () { tip.hidden = true; });
            }
            el.addEventListener('click', function (e) {
                e.stopPropagation();
                if (popFor === code) { closePop(false); return; }
                openPop(code, e.clientX, e.clientY, firstShape[code]);
            });
            el.addEventListener('keydown', function (e) {
                var i = order.indexOf(code), next = null;
                if (e.key === 'Enter' || e.key === ' ') { e.preventDefault(); var c = center(el); openPop(code, c.x, c.y, el); return; }
                if (e.key === 'ArrowRight' || e.key === 'ArrowDown') next = order[(i + 1) % order.length];
                else if (e.key === 'ArrowLeft' || e.key === 'ArrowUp') next = order[(i - 1 + order.length) % order.length];
                else if (e.key === 'Home') next = order[0];
                else if (e.key === 'End') next = order[order.length - 1];
                if (!next || !firstShape[next]) return;
                e.preventDefault();
                el.setAttribute('tabindex', '-1');
                firstShape[next].setAttribute('tabindex', '0');
                firstShape[next].focus();
            });
        });
        // Small-state key tiles open the same popover.
        $all('.wc-smallkey__t[data-c], .rk-smalltile[data-c]', map).forEach(function (t) {
            var code = t.getAttribute('data-c');
            if (!data[code]) return;
            if (t.tagName !== 'A' && t.tagName !== 'BUTTON') { t.setAttribute('tabindex', '0'); t.setAttribute('role', 'button'); }
            t.addEventListener('click', function (e) {
                if (e.ctrlKey || e.metaKey || e.shiftKey) return;
                e.preventDefault(); e.stopPropagation();
                var c = center(t); openPop(code, c.x, c.y, t);
            });
            t.addEventListener('keydown', function (e) {
                if (t.tagName === 'A') return;
                if (e.key === 'Enter' || e.key === ' ') { e.preventDefault(); var c = center(t); openPop(code, c.x, c.y, t); }
            });
        });
        document.addEventListener('click', function (e) { if (pop && !pop.contains(e.target)) closePop(false); });
        document.addEventListener('keydown', function (e) { if (e.key === 'Escape' && pop) closePop(true); });
        var lastW = window.innerWidth;
        window.addEventListener('resize', function () { if (window.innerWidth !== lastW) { lastW = window.innerWidth; closePop(false); } });
    });

    /* ---- SVG export of the map (fills inlined, title + legend + source line) ---- */
    $all('[data-rk-svg]').forEach(function (btn) {
        btn.addEventListener('click', function () {
            var section = btn.closest('.rk-map');
            var svg = section && section.querySelector('svg.wc-map__svg');
            if (!svg) return;
            var NS = 'http://www.w3.org/2000/svg';
            var clone = svg.cloneNode(true);
            var src = $all('*', svg), dst = $all('*', clone);
            src.forEach(function (el, i) {
                var cs = getComputedStyle(el), d = dst[i];
                if (!d || el.tagName === 'pattern' || el.closest('pattern')) return;
                ['fill', 'stroke', 'stroke-width', 'font-family', 'font-size', 'font-weight', 'text-anchor', 'dominant-baseline', 'display', 'opacity']
                    .forEach(function (p) { var v = cs.getPropertyValue(p); if (v) d.style.setProperty(p, v); });
            });
            var W = 959, H = 593, top = 56, bottom = 64;
            var out = document.createElementNS(NS, 'svg');
            out.setAttribute('xmlns', NS);
            out.setAttribute('viewBox', '0 0 ' + W + ' ' + (H + top + bottom));
            out.setAttribute('width', W);
            out.setAttribute('height', H + top + bottom);
            var bg = document.createElementNS(NS, 'rect');
            bg.setAttribute('width', '100%'); bg.setAttribute('height', '100%'); bg.setAttribute('fill', '#FFFFFF');
            out.appendChild(bg);
            function addText(str, x, y, size, weight, color) {
                var t = document.createElementNS(NS, 'text');
                t.setAttribute('x', x); t.setAttribute('y', y);
                t.setAttribute('font-family', 'Inter Tight, Arial, sans-serif');
                t.setAttribute('font-size', size); t.setAttribute('font-weight', weight); t.setAttribute('fill', color);
                t.textContent = str; out.appendChild(t);
            }
            addText(btn.getAttribute('data-rk-svg-title') || document.title, 16, 36, 24, 800, '#111111');
            var g = document.createElementNS(NS, 'g');
            g.setAttribute('transform', 'translate(0,' + top + ')');
            while (clone.firstChild) g.appendChild(clone.firstChild);
            out.appendChild(g);
            // Legend: one line of swatch + label per group (numeric legend buttons or status legend items).
            var x = 16, y = H + top + 22;
            $all('.wc-legend__btn, .rk-statuslegend li', section).forEach(function (item) {
                var sw = item.querySelector('.wc-legend__sw, .wc-status__swatch');
                var label = (item.querySelector('.wc-legend__label, .wc-status__label') || item).textContent.trim();
                var r = document.createElementNS(NS, 'rect');
                r.setAttribute('x', x); r.setAttribute('y', y - 11); r.setAttribute('width', 16); r.setAttribute('height', 12);
                r.setAttribute('stroke', '#7E838D');
                var bgc = sw ? getComputedStyle(sw).backgroundColor : '#E3E5EA';
                r.setAttribute('fill', bgc);
                out.appendChild(r);
                addText(label, x + 22, y, 13, 600, '#111111');
                x += 22 + label.length * 7 + 18;
                if (x > W - 140) { x = 16; y += 20; }
            });
            var source = btn.getAttribute('data-rk-svg-source');
            addText((source ? 'Source: ' + source + '. ' : '') + 'Map: USA Symbol, ' + location.host + location.pathname, 16, H + top + bottom - 10, 12, 400, '#5A5F6B');
            var blob = new Blob(['<?xml version="1.0" encoding="UTF-8"?>\n' + new XMLSerializer().serializeToString(out)], { type: 'image/svg+xml' });
            var a = document.createElement('a');
            a.href = URL.createObjectURL(blob);
            a.download = btn.getAttribute('data-rk-svg') || 'map.svg';
            document.body.appendChild(a);
            a.click();
            setTimeout(function () { URL.revokeObjectURL(a.href); a.remove(); }, 1000);
        });
    });
})();
