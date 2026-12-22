// =========================================================
// Wayora - utils.js  (loaded FIRST in every page that needs data)
// Small reusable helpers: DOM, URL, AJAX (JSON + XML) and card builders.
// =========================================================

// Where the ASP.NET Core API lives (relative to the HTML pages)
var API_URL = "api/";

// ===== 1. DOM helpers =====

// Create an element with a class and text. Returns the new element.
function el(tag, className, text) {
    var node = document.createElement(tag);
    if (className) {
        node.className = className;
    }
    if (text !== undefined && text !== null && text !== "") {
        node.textContent = text;
    }
    return node;
}

// Remove every child of an element.
function clearNode(node) {
    while (node.firstChild) {
        node.removeChild(node.firstChild);
    }
}

// Fill a <ul> with <li> items. "items" is an array of strings.
function fillList(id, items) {
    var list = document.getElementById(id);
    clearNode(list);
    for (var i = 0; i < items.length; i++) {
        list.appendChild(el("li", "", items[i]));
    }
}

// Show or hide an element using the .hidden class.
function setHidden(node, hidden) {
    if (node) {
        node.classList.toggle("hidden", hidden);
    }
}

// Put a message in a notice element and show it.
function showNotice(node, text) {
    if (node) {
        node.textContent = text;
        setHidden(node, false);
    }
}

// Set placeholders from JavaScript (keeps the XHTML 1.0 pages valid).
function setPlaceholders(map) {
    for (var id in map) {
        var field = document.getElementById(id);
        if (field) {
            field.setAttribute("placeholder", map[id]);
        }
    }
}

// ===== 2. URL helpers =====

// Read ?name=value from the address bar. Returns null if missing.
function getParam(name) {
    return new URLSearchParams(window.location.search).get(name);
}

// Build a query string from an object. Arrays become purpose=a&purpose=b (ASP.NET reads them as a list)
function buildQuery(params) {
    var parts = [];
    for (var key in params) {
        var value = params[key];
        if (Array.isArray(value)) {
            for (var i = 0; i < value.length; i++) {
                parts.push(encodeURIComponent(key) + "=" + encodeURIComponent(value[i]));
            }
        } else if (value !== "" && value !== null && value !== undefined) {
            parts.push(encodeURIComponent(key) + "=" + encodeURIComponent(value));
        }
    }
    return parts.join("&");
}

// ===== 3. AJAX helpers (Fetch API) =====

var NETWORK_MESSAGE = "We could not reach the server. Start the project in Visual Studio (press F5) and open the site from the address it shows (http://localhost:5080/).";

// Ask the server for JSON. Returns a Promise with the parsed object.
// Rejects with an Error that has a friendly message.
function requestJSON(url, options) {
    return fetch(url, options).then(function (response) {
        return response.text().then(function (text) {
            var data;
            try {
                data = JSON.parse(text);
            } catch (e) {
                throw new Error("The server sent an answer that is not valid JSON. Run the project from Visual Studio and open it from http://localhost:5080/ (not from a file).");
            }
            if (!response.ok || data.success === false) {
                var error = new Error(data.error || "The request failed.");
                error.status = response.status;
                error.details = data.errors || null;
                throw error;
            }
            return data;
        });
    }, function () {
        throw new Error(NETWORK_MESSAGE);      // fetch itself failed (server off)
    });
}

// Ask the server for XML. Returns a Promise with an XML Document.
function requestXML(url) {
    return fetch(url).then(function (response) {
        return response.text().then(function (text) {
            if (!response.ok) {
                var message = "The request failed.";
                try {
                    message = JSON.parse(text).error || message;
                } catch (e) {
                    // not JSON: keep the default message
                }
                throw new Error(message);
            }
            var xml = new DOMParser().parseFromString(text, "application/xml");
            if (xml.getElementsByTagName("parsererror").length > 0) {
                throw new Error("The server sent XML that could not be read.");
            }
            return xml;
        });
    }, function () {
        throw new Error(NETWORK_MESSAGE);
    });
}

// Wait "ms" milliseconds before running a function (used for live search).
// Returns a new function, so typing fast sends only one request.
function debounce(callback, ms) {
    var timer = null;
    return function () {
        clearTimeout(timer);
        timer = setTimeout(callback, ms);
    };
}

// ===== 4. Small formatting helpers =====

function formatPrice(amount) {
    return "$" + Number(amount).toLocaleString("en-US");
}

var PURPOSE_LABELS = { tourism: "Tourism", study: "Study", work: "Work", other: "Other" };
var CONTINENT_LABELS = {
    "europe": "Europe", "asia": "Asia", "africa": "Africa",
    "north-america": "North America", "south-america": "South America", "oceania": "Oceania"
};

// Return a copy of the purposes in the usual order: tourism, study, work, other
function sortPurposes(purposes) {
    var order = ["tourism", "study", "work", "other"];
    return purposes.slice().sort(function (a, b) {
        return order.indexOf(a) - order.indexOf(b);
    });
}

function purposeLabel(purpose) {
    return PURPOSE_LABELS[purpose] || purpose;
}

function continentLabel(continent) {
    return CONTINENT_LABELS[continent] || continent;
}

// Small "Loading" cards that are shown while the server answers.
function showSkeletons(container, count, className) {
    clearNode(container);
    for (var i = 0; i < count; i++) {
        container.appendChild(el("div", "skeleton " + (className || "")));
    }
}

// Read the statistics (number of countries, agencies...) once. Returns a Promise.
var statsPromise = null;
function loadStats() {
    if (!statsPromise) {
        statsPromise = requestJSON(API_URL + "stats").then(function (data) {
            return data.stats;
        });
    }
    return statsPromise;
}

// Put a number in an element (if the element exists on this page).
function setNumber(id, value) {
    var node = document.getElementById(id);
    if (node) {
        node.textContent = value;
    }
}

// Find the count for one key, e.g. countFor(stats.purposes, "study")
function countFor(list, key) {
    for (var i = 0; i < list.length; i++) {
        if (list[i].key === key) {
            return list[i].count;
        }
    }
    return 0;
}

// ===== 5. Country card (home, countries and search pages) =====
// Photo on top with the name written on it, rating badge, then text, tags, price and link.
function createCountryCard(c) {
    var link = "country.html?name=" + encodeURIComponent(c.slug);
    var card = el("article", "dest-card");

    var media = el("a", "dest-media");
    media.href = link;
    media.title = "Open " + c.name;
    var photo = el("img", "dest-img");
    photo.src = c.image;
    photo.alt = c.name + " landmarks";
    media.appendChild(photo);
    media.appendChild(el("span", "rating-badge", c.rating.toFixed(1)));

    var nameRow = el("span", "dest-name");
    var flag = el("img", "flag-img");
    flag.src = "images/flags/" + c.flag + ".svg";
    flag.alt = c.name + " flag";
    nameRow.appendChild(flag);
    nameRow.appendChild(el("span", "", c.name));
    media.appendChild(nameRow);

    var body = el("div", "dest-body");
    body.appendChild(el("p", "dest-meta", continentLabel(c.continent) + " \u00B7 " + c.capital));
    body.appendChild(el("p", "dest-text", c.short));

    var tags = el("p", "tag-row");
    var purposes = sortPurposes(c.purposes);
    for (var i = 0; i < purposes.length; i++) {
        tags.appendChild(el("span", "tag", purposeLabel(purposes[i])));
    }
    body.appendChild(tags);

    var foot = el("div", "dest-foot");
    var price = el("span", "card-price");
    price.appendChild(el("small", "", "from "));
    price.appendChild(document.createTextNode(formatPrice(c.budget)));
    var more = el("a", "link-more", "View Details");
    more.href = link;
    foot.appendChild(price);
    foot.appendChild(more);
    body.appendChild(foot);

    card.appendChild(media);
    card.appendChild(body);
    return card;
}
