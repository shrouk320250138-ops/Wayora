// =========================================================
// Wayora - agency.js  (used in agencies.html and agency.html)
//  - agencies.html : loads the organizations as XML (api/agencies/xml),
//                    reads them with DOMParser, draws the cards; search, type chips, country filter
//  - agency.html   : reads ?name=daad and loads the profile as JSON (api/agencies/daad)
// Needs: js/utils.js loaded before this file.
// =========================================================

// =========================================================
// PART 1: agencies.html (list, XML data)
// =========================================================
var agencyGrid = document.getElementById("agency-grid");
var selectedTag = "";

// Text of the first child element with this tag name ("" if missing)
function xmlText(parent, tagName) {
    var node = parent.getElementsByTagName(tagName)[0];
    return node ? node.textContent : "";
}

// Text of every child element with this tag name, as an array
function xmlList(parent, tagName) {
    var nodes = parent.getElementsByTagName(tagName);
    var list = [];
    for (var i = 0; i < nodes.length; i++) {
        list.push(nodes[i].textContent);
    }
    return list;
}

// Turn one <agency> XML node into a plain JavaScript object
function readAgencyNode(node) {
    return {
        slug: node.getAttribute("id"),
        name: xmlText(node, "name"),
        type: xmlText(node, "type"),
        location: xmlText(node, "location"),
        tagline: xmlText(node, "tagline"),
        logo: xmlText(node, "logo"),
        tags: xmlList(node, "tag"),
        countries: xmlList(node, "country")
    };
}

function createAgencyCard(a) {
    var card = el("article", "card agency-card");

    var top = el("div", "agency-top");
    var logo = el("img", "agency-logo");
    logo.src = a.logo;
    logo.alt = a.name + " badge";
    top.appendChild(logo);
    top.appendChild(el("span", "type-badge", a.type));

    var tags = el("p", "tag-row");
    for (var i = 0; i < a.tags.length; i++) {
        tags.appendChild(el("span", "tag", a.tags[i]));
    }

    var link = el("a", "link-more", "View Profile");
    link.href = "agency.html?name=" + encodeURIComponent(a.slug);

    card.appendChild(top);
    card.appendChild(el("h3", "", a.name));
    card.appendChild(el("p", "city", a.location));
    card.appendChild(el("p", "agency-tagline", a.tagline));
    card.appendChild(el("p", "agency-countries", a.countries.length + (a.countries.length === 1 ? " country: " : " countries: ") + a.countries.join(", ")));
    card.appendChild(tags);
    card.appendChild(link);
    return card;
}

// Ask the API for the XML list (with the current filters) and draw it
function loadAgencies() {
    var text = document.getElementById("agency-search").value.trim();
    var country = document.getElementById("agency-country").value;
    var none = document.getElementById("agency-none");
    var count = document.getElementById("agency-count");
    showSkeletons(agencyGrid, 3, "skeleton-agency");

    requestXML(API_URL + "agencies/xml?" + buildQuery({ q: text, tag: selectedTag, country: country })).then(function (xml) {
        var nodes = xml.getElementsByTagName("agency");
        clearNode(agencyGrid);
        for (var i = 0; i < nodes.length; i++) {
            agencyGrid.appendChild(createAgencyCard(readAgencyNode(nodes[i])));
        }
        count.textContent = nodes.length + (nodes.length === 1 ? " organization found" : " organizations found");
        if (nodes.length === 0) {
            showNotice(none, "No organizations found. Try another word or filter.");
        } else {
            setHidden(none, true);
        }
    }).catch(function (error) {
        clearNode(agencyGrid);
        count.textContent = "";
        showNotice(none, error.message);
    });
}

// make one chip look selected
function selectChip(value) {
    var chips = document.querySelectorAll("#agency-chips .chip");
    for (var i = 0; i < chips.length; i++) {
        chips[i].classList.toggle("active", chips[i].value === value);
    }
    selectedTag = value;
}

// Fill the country dropdown from the countries API (JSON), then select "wanted"
function fillCountrySelect(wanted) {
    var select = document.getElementById("agency-country");
    return requestJSON(API_URL + "countries?" + buildQuery({ per_page: 30, sort: "name" })).then(function (data) {
        for (var i = 0; i < data.items.length; i++) {
            var option = el("option", "", data.items[i].name);
            option.value = data.items[i].slug;
            select.appendChild(option);
        }
        if (wanted) {
            select.value = wanted;
        }
    }).catch(function () {
        // the list still works without the dropdown
    });
}

if (agencyGrid) {
    var searchInput = document.getElementById("agency-search");
    setPlaceholders({ "agency-search": "Search by name, city, service or country..." });

    var startText = getParam("q");
    if (startText) {
        searchInput.value = startText.slice(0, 60);
    }
    var startTag = getParam("tag");
    if (startTag) {
        selectChip(startTag);
    }

    searchInput.addEventListener("input", debounce(loadAgencies, 250));
    document.getElementById("agency-search-form").addEventListener("submit", function (e) {
        e.preventDefault();       // do not reload the page
        loadAgencies();
    });
    document.getElementById("agency-country").addEventListener("change", loadAgencies);

    // type chips (All / Study / Scholarships / Exchange / Work)
    var chips = document.querySelectorAll("#agency-chips .chip");
    for (var c = 0; c < chips.length; c++) {
        chips[c].addEventListener("click", function () {
            selectChip(this.value);
            loadAgencies();
        });
    }

    fillCountrySelect(getParam("country")).then(loadAgencies);
}

// =========================================================
// PART 2: agency.html (one profile, JSON data)
// =========================================================
var profileTitle = document.getElementById("agency-title");

// Fill the profile page with the agency object sent by the API
function showAgency(a) {
    document.title = a.name + " - Wayora";
    profileTitle.textContent = a.name;
    document.getElementById("agency-type").textContent = a.type;
    document.getElementById("agency-tagline").textContent = a.tagline;
    document.getElementById("agency-city").textContent = a.location;
    document.getElementById("agency-about").textContent = a.about;
    document.getElementById("agency-logo").src = a.logo;
    document.getElementById("agency-logo").alt = a.name + " badge";

    var tagBox = document.getElementById("agency-tags");
    clearNode(tagBox);
    for (var t = 0; t < a.tags.length; t++) {
        tagBox.appendChild(el("span", "tag", a.tags[t]));
    }

    fillList("list-services", a.services);

    // countries (each one links to its details page)
    var list = document.getElementById("list-countries");
    clearNode(list);
    for (var j = 0; j < a.countries.length; j++) {
        var li = el("li");
        var link = el("a", "", a.countries[j].name);
        link.href = "country.html?name=" + encodeURIComponent(a.countries[j].slug);
        li.appendChild(link);
        list.appendChild(li);
    }

    // details table + official website button (opens in a new tab)
    document.getElementById("agency-address").textContent = a.location;
    document.getElementById("agency-type-cell").textContent = a.type;
    var site = document.getElementById("agency-website");
    clearNode(site);
    var siteLink = el("a", "", a.website.replace(/^https?:\/\//, "").replace(/\/$/, ""));
    siteLink.href = a.website;
    siteLink.target = "_blank";
    siteLink.rel = "noopener";
    site.appendChild(siteLink);
    document.getElementById("agency-contact-btn").href = a.website;
}

function showAgencyError(message) {
    setHidden(document.getElementById("agency-content"), true);
    document.getElementById("agency-error-text").textContent = message;
    setHidden(document.getElementById("agency-error"), false);
}

if (profileTitle) {
    var wantedAgency = getParam("name") || "british-council";
    requestJSON(API_URL + "agencies/" + encodeURIComponent(wantedAgency)).then(function (data) {
        showAgency(data.agency);
    }).catch(function (error) {
        showAgencyError(error.message);
    });
}
