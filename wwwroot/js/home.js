// =========================================================
// Wayora - home.js  (used in index.html only)
// Loads from the ASP.NET API (JSON):
//  - budget-friendly suggestions under the search panel
//  - the best rated countries in a carousel
//  - the statistics (numbers, continents, purposes)
// Needs: js/utils.js loaded before this file.
// =========================================================

// representative picture for each continent tile
var CONTINENT_IMAGES = {
    "europe": "images/countries/france.svg",
    "asia": "images/countries/japan.svg",
    "africa": "images/countries/egypt.svg",
    "north-america": "images/countries/usa.svg",
    "south-america": "images/countries/peru.svg",
    "oceania": "images/countries/new-zealand.svg"
};

// One small white suggestion card: picture, name, price and a heart button
function createSuggestion(c) {
    var card = el("div", "suggest-card");

    var link = el("a", "suggest-link");
    link.href = "country.html?name=" + encodeURIComponent(c.slug);
    var img = el("img", "");
    img.src = c.image;
    img.alt = c.name;
    var text = el("span", "suggest-text");
    text.appendChild(el("strong", "", c.name + ", " + continentLabel(c.continent)));
    text.appendChild(el("small", "", "from " + formatPrice(c.budget)));
    link.appendChild(img);
    link.appendChild(text);

    var heart = el("button", "heart");
    heart.type = "button";
    heart.title = "Save " + c.name;
    var icon = el("img", "");
    icon.src = "images/ui/heart-v.svg";
    icon.alt = "Save";
    heart.appendChild(icon);
    heart.addEventListener("click", function () {
        toggleLike(heart, c.name);
    });

    card.appendChild(link);
    card.appendChild(heart);
    return card;
}

// Mark / unmark a suggestion as liked. Returns the new state (true = liked).
function toggleLike(button, name) {
    var liked = !button.classList.contains("liked");
    button.classList.toggle("liked", liked);
    button.title = (liked ? "Saved: " : "Save ") + name;
    return liked;
}

// One continent tile (link to the countries page with the filter)
function createContinentTile(key, count) {
    var tile = el("a", "continent-tile");
    tile.href = "countries.html?continent=" + encodeURIComponent(key);
    var img = el("img", "");
    img.src = CONTINENT_IMAGES[key];
    img.alt = continentLabel(key);
    tile.appendChild(img);
    var label = el("span", "continent-label");
    label.appendChild(el("strong", "", continentLabel(key)));
    label.appendChild(el("small", "", count + (count === 1 ? " country" : " countries")));
    tile.appendChild(label);
    return tile;
}

// Scroll the carousel left (-1) or right (+1) by one card
function scrollCarousel(track, direction) {
    var card = track.querySelector(".dest-card");
    var step = card ? card.offsetWidth + 26 : 300;
    track.scrollBy({ left: direction * step, behavior: "smooth" });
}

function loadSuggestions() {
    var box = document.getElementById("suggest-grid");
    showSkeletons(box, 4, "skeleton-small");
    requestJSON(API_URL + "countries?" + buildQuery({ sort: "budget", per_page: 4 })).then(function (data) {
        clearNode(box);
        for (var i = 0; i < data.items.length; i++) {
            box.appendChild(createSuggestion(data.items[i]));
        }
    }).catch(function () {
        clearNode(box);
    });
}

function loadFeatured() {
    var track = document.getElementById("featured-grid");
    showSkeletons(track, 3, "skeleton-card");
    requestJSON(API_URL + "countries?" + buildQuery({ sort: "rating", per_page: 8 })).then(function (data) {
        clearNode(track);
        for (var i = 0; i < data.items.length; i++) {
            track.appendChild(createCountryCard(data.items[i]));
        }
    }).catch(function (error) {
        clearNode(track);
        showNotice(document.getElementById("featured-error"), error.message);
    });
}

function loadHomeStats() {
    loadStats().then(function (stats) {
        setNumber("stat-countries", stats.countries);
        setNumber("stat-agencies", stats.agencies);
        setNumber("hero-stats", stats.countries + " countries on " + stats.continents.length + " continents");
        var keys = ["tourism", "study", "work", "other"];
        for (var i = 0; i < keys.length; i++) {
            setNumber("count-" + keys[i], countFor(stats.purposes, keys[i]));
        }
        var grid = document.getElementById("continent-grid");
        clearNode(grid);
        for (var key in CONTINENT_IMAGES) {
            grid.appendChild(createContinentTile(key, countFor(stats.continents, key)));
        }
    }).catch(function () {
        // the numbers written in the page stay as they are
    });
}

if (document.getElementById("featured-grid")) {
    setPlaceholders({ "qs-country": "Example: Japan" });

    var track = document.getElementById("featured-grid");
    document.getElementById("carousel-prev").addEventListener("click", function () { scrollCarousel(track, -1); });
    document.getElementById("carousel-next").addEventListener("click", function () { scrollCarousel(track, 1); });

    loadSuggestions();
    loadFeatured();
    loadHomeStats();
}
