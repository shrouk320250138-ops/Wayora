// =========================================================
// Wayora - script.js  (used in countries.html and search.html)
// Reads the filters, asks the ASP.NET API (api/countries) for the matching
// countries with AJAX, and draws the cards + pagination from the JSON answer.
// Needs: js/utils.js loaded before this file.
// =========================================================

// ===== 1. Get the elements from the page =====
var grid = document.getElementById("country-grid");
var searchBtn = document.getElementById("search-btn");
var nameInput = document.getElementById("country-name");
var purposeSelect = document.getElementById("purpose");                // search.html (dropdown)
var continentSelect = document.getElementById("continent-select");     // search.html (dropdown)
var sortSelect = document.getElementById("sort-select");               // both pages
var purposeChecks = document.querySelectorAll(".purpose-filter");      // countries.html (checkboxes)
var continentRadios = document.querySelectorAll("input[name='continent']");
var clearBtn = document.getElementById("clear-filters");
var noResult = document.getElementById("no-result");
var countText = document.getElementById("results-count");
var pagination = document.getElementById("pagination");

var PER_PAGE = 6;          // cards per page
var currentPage = 1;
var requestNumber = 0;     // used to ignore old answers

// ===== 2. Read the current filter values =====
function getCheckedPurposes() {
    var list = [];
    for (var i = 0; i < purposeChecks.length; i++) {
        if (purposeChecks[i].checked) {
            list.push(purposeChecks[i].value);
        }
    }
    // search.html: one purpose from the dropdown
    if (purposeSelect && purposeSelect.value !== "all") {
        list.push(purposeSelect.value);
    }
    return list;
}

function getContinent() {
    if (continentSelect) {
        return continentSelect.value;
    }
    for (var i = 0; i < continentRadios.length; i++) {
        if (continentRadios[i].checked) {
            return continentRadios[i].value;
        }
    }
    return "all";
}

// all filters in one object (the keys are the names the API expects)
function getFilters() {
    return {
        q: nameInput ? nameInput.value.trim() : "",
        purpose: getCheckedPurposes(),
        continent: getContinent(),
        sort: sortSelect ? sortSelect.value : "name",
        page: currentPage,
        per_page: PER_PAGE
    };
}

// ===== 3. Draw the page numbers =====
function drawPagination(totalPages) {
    clearNode(pagination);
    if (totalPages <= 1) {
        return;
    }
    for (var p = 1; p <= totalPages; p++) {
        var btn = el("button", p === currentPage ? "active" : "", String(p));
        btn.type = "button";
        btn.title = "Page " + p;
        btn.addEventListener("click", (function (page) {
            return function () {
                loadCountries(page);
                grid.scrollIntoView({ behavior: "smooth", block: "start" });
            };
        })(p));
        pagination.appendChild(btn);
    }
}

// ===== 4. Draw the cards from the JSON answer =====
function renderCountries(data) {
    clearNode(grid);
    for (var i = 0; i < data.items.length; i++) {
        grid.appendChild(createCountryCard(data.items[i]));
    }

    if (data.total === 0) {
        showNotice(noResult, "No countries found. Try another name or change the filters.");
    } else {
        setHidden(noResult, true);
    }
    countText.textContent = data.total + (data.total === 1 ? " country found" : " countries found");
    currentPage = data.page;
    drawPagination(data.pages);
}

// ===== 5. The main function: ask the API, then show the answer =====
function loadCountries(page) {
    currentPage = page || 1;
    requestNumber++;
    var thisRequest = requestNumber;
    showSkeletons(grid, 3, "skeleton-card");

    requestJSON(API_URL + "countries?" + buildQuery(getFilters())).then(function (data) {
        if (thisRequest === requestNumber) {          // ignore answers that arrived late
            renderCountries(data);
        }
    }).catch(function (error) {
        clearNode(grid);
        clearNode(pagination);
        countText.textContent = "";
        showNotice(noResult, error.message);
    });
}

// ===== 6. Put the filters back to the start values =====
function resetFilters() {
    if (nameInput) {
        nameInput.value = "";
    }
    for (var i = 0; i < purposeChecks.length; i++) {
        purposeChecks[i].checked = true;
    }
    for (var r = 0; r < continentRadios.length; r++) {
        continentRadios[r].checked = (continentRadios[r].value === "all");
    }
    if (sortSelect) {
        sortSelect.value = "name";
    }
}

// Pre-select the filters from the address, e.g. countries.html?purpose=study&continent=asia
function applyUrlFilters() {
    var wantedPurpose = getParam("purpose");
    var wantedText = getParam("q");
    var wantedContinent = getParam("continent");
    var wantedSort = getParam("sort");

    if (wantedText && nameInput) {
        nameInput.value = wantedText.slice(0, 60);
    }
    if (wantedPurpose && wantedPurpose !== "all") {
        if (purposeSelect) {
            purposeSelect.value = wantedPurpose;
        }
        for (var i = 0; i < purposeChecks.length; i++) {
            purposeChecks[i].checked = (purposeChecks[i].value === wantedPurpose);
        }
    }
    if (wantedContinent) {
        if (continentSelect) {
            continentSelect.value = wantedContinent;
        }
        for (var r = 0; r < continentRadios.length; r++) {
            continentRadios[r].checked = (continentRadios[r].value === wantedContinent);
        }
    }
    if (wantedSort && sortSelect) {
        sortSelect.value = wantedSort;
    }
}

// ===== 7. Start =====
if (grid) {
    setPlaceholders({ "country-name": "Search for a country or capital..." });
    applyUrlFilters();

    var searchNow = function () { loadCountries(1); };
    var searchSoon = debounce(searchNow, 250);

    if (searchBtn) {
        searchBtn.addEventListener("click", function (e) {
            e.preventDefault();
            searchNow();
        });
    }
    if (nameInput) {
        nameInput.addEventListener("input", searchSoon);
        nameInput.addEventListener("keydown", function (e) {
            if (e.key === "Enter") {
                e.preventDefault();      // do not reload the page
                searchNow();
            }
        });
    }
    var searchForm = document.getElementById("search-form");
    if (searchForm) {
        searchForm.addEventListener("submit", function (e) {
            e.preventDefault();
            searchNow();
        });
    }
    var selects = [purposeSelect, continentSelect, sortSelect];
    for (var s = 0; s < selects.length; s++) {
        if (selects[s]) {
            selects[s].addEventListener("change", searchNow);
        }
    }
    for (var j = 0; j < purposeChecks.length; j++) {
        purposeChecks[j].addEventListener("change", searchNow);
    }
    for (var k = 0; k < continentRadios.length; k++) {
        continentRadios[k].addEventListener("change", searchNow);
    }
    if (clearBtn) {
        clearBtn.addEventListener("click", function () {
            resetFilters();
            searchNow();
        });
    }

    loadCountries(1);
}
