// =========================================================
// Wayora - country.js  (used in country.html only)
// Reads ?name=japan from the link, asks the ASP.NET API (api/countries/japan)
// for the details with AJAX (JSON), and fills the page.
// Needs: js/utils.js loaded before this file.
// =========================================================

// Words shown next to each kind of official link
var RESOURCE_KINDS = { tourism: "Tourism", study: "Study", visa: "Visa", work: "Work" };

// ===== 1. Helper: fill the "Top Attractions" tiles =====
function fillAttractions(items) {
    var box = document.getElementById("attractions-list");
    clearNode(box);
    for (var i = 0; i < items.length; i++) {
        var tile = el("div", "attraction");
        var icon = el("span", "emoji", items[i].icon);
        icon.setAttribute("aria-hidden", "true");
        tile.appendChild(icon);
        tile.appendChild(el("span", "", items[i].name));
        box.appendChild(tile);
    }
}

// ===== 2. Helper: small tags under the title =====
function fillBadges(country) {
    var box = document.getElementById("country-badges");
    clearNode(box);
    var purposes = sortPurposes(country.purposes);
    for (var i = 0; i < purposes.length; i++) {
        box.appendChild(el("span", "tag", purposeLabel(purposes[i])));
    }
    box.appendChild(el("span", "tag tag-strong", "\u2605 " + country.rating.toFixed(1)));
    box.appendChild(el("span", "tag tag-strong", "From " + formatPrice(country.budget)));
}

// ===== 3. Helper: official websites (open in a new tab) =====
function fillResources(resources) {
    var list = document.getElementById("resources-list");
    clearNode(list);
    if (resources.length === 0) {
        list.appendChild(el("li", "muted", "No official links yet."));
        return;
    }
    for (var i = 0; i < resources.length; i++) {
        var li = el("li");
        li.appendChild(el("span", "kind kind-" + resources[i].kind, RESOURCE_KINDS[resources[i].kind] || resources[i].kind));
        var a = el("a", "", resources[i].title);
        a.href = resources[i].url;
        a.target = "_blank";
        a.rel = "noopener";
        li.appendChild(a);
        list.appendChild(li);
    }
}

// ===== 4. Helper: organizations that work with this country =====
function fillAgencies(country) {
    var list = document.getElementById("country-agencies");
    clearNode(list);
    if (country.agencies.length === 0) {
        list.appendChild(el("li", "muted", "No organization listed yet for this country."));
    }
    for (var i = 0; i < country.agencies.length; i++) {
        var li = el("li");
        var a = el("a", "", country.agencies[i].name);
        a.href = "agency.html?name=" + encodeURIComponent(country.agencies[i].slug);
        li.appendChild(a);
        list.appendChild(li);
    }
    document.getElementById("country-agencies-link").href = "agencies.html?country=" + encodeURIComponent(country.slug);
}

// ===== 5. Put the data into the page =====
function showCountry(c) {
    document.title = c.name + " - Wayora";

    var banner = document.getElementById("country-banner-img");
    banner.src = c.image;
    banner.alt = c.name + " landscape";

    var photo = document.getElementById("country-photo");
    photo.src = c.image;
    photo.alt = c.name + " landmarks";

    var flag = document.getElementById("country-flag");
    flag.src = "images/flags/" + c.flag + ".svg";
    flag.alt = c.name + " flag";

    document.getElementById("country-continent").textContent = continentLabel(c.continent);
    document.getElementById("country-title").textContent = c.name;
    document.getElementById("country-tagline").textContent = c.tagline;
    document.getElementById("country-capital").textContent = c.capital;
    document.getElementById("country-language").textContent = c.language;
    document.getElementById("country-currency").textContent = c.currency;
    document.getElementById("country-time").textContent = c.bestTime;
    document.getElementById("country-visa").textContent = c.visa;
    document.getElementById("country-timezone").textContent = c.timezone;

    fillBadges(c);
    fillAttractions(c.attractions);
    fillList("list-tourism", c.opportunities.tourism);
    fillList("list-study", c.opportunities.study);
    fillList("list-work", c.opportunities.work);
    fillResources(c.resources);
    fillAgencies(c);
}

// ===== 6. If something goes wrong, show a friendly message =====
function showCountryError(message) {
    setHidden(document.getElementById("country-content"), true);
    document.getElementById("country-error-text").textContent = message;
    setHidden(document.getElementById("country-error"), false);
}

// ===== 7. Start: read the name from the address and ask the API =====
var wantedCountry = getParam("name") || "japan";

requestJSON(API_URL + "countries/" + encodeURIComponent(wantedCountry)).then(function (data) {
    showCountry(data.country);
}).catch(function (error) {
    showCountryError(error.message);
});
