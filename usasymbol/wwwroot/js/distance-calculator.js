(function () {
    "use strict";

    var panel = document.getElementById("distance-calc");
    if (!panel) return;

    var calculateUrl = panel.getAttribute("data-calculate-url");
    var form = document.getElementById("dc-form");
    var fromInput = document.getElementById("dc-from");
    var toInput = document.getElementById("dc-to");
    var swapBtn = document.getElementById("dc-swap");
    var statusEl = document.getElementById("dc-status");
    var resultEl = document.getElementById("dc-result");

    function escapeHtml(value) {
        return String(value == null ? "" : value).replace(/[&<>"']/g, function (ch) {
            return { "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[ch];
        });
    }

    function setStatus(message, isError) {
        statusEl.textContent = message || "";
        statusEl.classList.toggle("is-error", !!isError);
    }

    function placeLabel(p) {
        return escapeHtml(p.city) + ', ' + escapeHtml(p.stateCode) + ' ' + escapeHtml(p.zip);
    }

    function render(data) {
        if (data.miles == null) {
            resultEl.innerHTML = '<p class="wt-note">Distance could not be calculated for one of these ZIP codes (missing coordinates).</p>';
            return;
        }

        resultEl.innerHTML =
            '<div class="wt-dist">' +
                '<div class="wt-dist-figure"><div class="wt-dist-value">' + data.miles.toLocaleString("en-US") + '</div><div class="wt-dist-unit">Miles</div></div>' +
                '<div class="wt-dist-figure"><div class="wt-dist-value">' + data.kilometers.toLocaleString("en-US") + '</div><div class="wt-dist-unit">Kilometers</div></div>' +
            '</div>' +
            '<div class="wt-results" style="margin-top:16px;">' +
                '<div class="wt-result"><div class="wt-result-body"><div class="wt-result-title">' + placeLabel(data.from) + '</div><div class="wt-result-sub"><a href="/states/' + escapeHtml(data.from.stateSlug) + '">' + escapeHtml(data.from.stateName) + '</a></div></div></div>' +
                '<div class="wt-result"><div class="wt-result-body"><div class="wt-result-title">' + placeLabel(data.to) + '</div><div class="wt-result-sub"><a href="/states/' + escapeHtml(data.to.stateSlug) + '">' + escapeHtml(data.to.stateName) + '</a></div></div></div>' +
            '</div>';
    }

    swapBtn.addEventListener("click", function () {
        var tmp = fromInput.value;
        fromInput.value = toInput.value;
        toInput.value = tmp;
    });

    form.addEventListener("submit", function (e) {
        e.preventDefault();

        var fromZip = fromInput.value.trim();
        var toZip = toInput.value.trim();

        if (!/^\d{3,5}$/.test(fromZip) || !/^\d{3,5}$/.test(toZip)) {
            setStatus("Enter two valid 5-digit ZIP codes.", true);
            resultEl.innerHTML = "";
            return;
        }

        setStatus("Calculating…", false);

        var params = new URLSearchParams({ fromZip: fromZip, toZip: toZip });

        fetch(calculateUrl + "?" + params.toString(), { headers: { "Accept": "application/json" } })
            .then(function (res) { return res.json(); })
            .then(function (data) {
                if (!data.found) {
                    setStatus("One or both ZIP codes could not be found.", true);
                    resultEl.innerHTML = "";
                    return;
                }
                setStatus("", false);
                render(data.result);
            })
            .catch(function () {
                setStatus("Something went wrong. Please try again.", true);
            });
    });
})();
