// =========================================================
// Wayora - stats.js  (used in purpose.html and about.html)
// Fills the numbers on the page from the ASP.NET API (api/stats, JSON).
// Needs: js/utils.js loaded before this file.
// =========================================================

// Count up from 0 to the final number (small animation). Returns nothing.
function animateNumber(id, target) {
    var node = document.getElementById(id);
    if (!node) {
        return;
    }
    var start = null;
    function step(time) {
        if (start === null) {
            start = time;
        }
        var progress = Math.min((time - start) / 700, 1);
        node.textContent = Math.round(target * progress);
        if (progress < 1) {
            window.requestAnimationFrame(step);
        }
    }
    window.requestAnimationFrame(step);
}

loadStats().then(function (stats) {
    // purpose.html
    var keys = ["tourism", "study", "work", "other"];
    for (var i = 0; i < keys.length; i++) {
        setNumber("count-" + keys[i], countFor(stats.purposes, keys[i]));
    }
    // about.html
    animateNumber("about-countries", stats.countries);
    animateNumber("about-continents", stats.continents.length);
    animateNumber("about-agencies", stats.agencies);
    animateNumber("about-links", stats.links);
}).catch(function () {
    // keep the numbers written in the page
});
