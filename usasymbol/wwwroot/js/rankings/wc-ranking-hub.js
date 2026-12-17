/* White Cube rankings hub, category hubs, tag pages (Views/Rankings/Directory.cshtml, Tag.cshtml):
   filters apply on change (the Apply button stays only as a no-JS fallback) and the "More topics" chip toggle. */
(function () {
    'use strict';
    document.querySelectorAll('[data-rkh-filters]').forEach(function (form) {
        form.classList.add('is-auto');
        form.querySelectorAll('[data-rkh-auto]').forEach(function (sel) {
            sel.addEventListener('change', function () { form.requestSubmit ? form.requestSubmit() : form.submit(); });
        });
    });
    document.querySelectorAll('[data-rkh-more]').forEach(function (btn) {
        var group = document.getElementById(btn.getAttribute('aria-controls'));
        var label = btn.textContent;
        btn.addEventListener('click', function () {
            var open = btn.getAttribute('aria-expanded') !== 'true';
            btn.setAttribute('aria-expanded', open ? 'true' : 'false');
            group.classList.toggle('is-open', open);
            btn.textContent = open ? 'Fewer topics' : label;
        });
    });
})();
