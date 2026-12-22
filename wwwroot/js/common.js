// =========================================================
// Wayora - common.js  (used in ALL pages)
// 1) opens and closes the mobile menu (hamburger button)
// 2) adds the accessibility attributes (aria-*) with JavaScript
// 3) shows sections with a soft animation when they scroll into view
// 4) makes the navbar solid after the visitor scrolls (home page)
// =========================================================

var toggleBtn = document.getElementById("nav-toggle");
var menu = document.getElementById("nav-menu");

// open (true) or close (false) the mobile menu
function setMenu(open) {
    menu.classList.toggle("open", open);
    toggleBtn.classList.toggle("open", open);
    toggleBtn.setAttribute("aria-expanded", open ? "true" : "false");
    toggleBtn.setAttribute("title", open ? "Close menu" : "Open menu");
}

// accessibility labels (added here, so the XHTML 1.0 pages stay valid)
function addAccessibility() {
    var current = document.querySelector("#nav-links a.current");
    if (current) {
        current.setAttribute("aria-current", "page");
    }
    document.getElementById("nav-links").setAttribute("role", "navigation");
    document.getElementById("nav-links").setAttribute("aria-label", "Main menu");
    toggleBtn.setAttribute("aria-label", "Open menu");
    toggleBtn.setAttribute("aria-controls", "nav-menu");
    toggleBtn.setAttribute("aria-expanded", "false");
}

// Add the class "visible" when an element enters the screen (CSS does the animation).
// Returns how many elements are watched.
function revealOnScroll(selector) {
    var items = document.querySelectorAll(selector);
    if (!("IntersectionObserver" in window)) {
        for (var i = 0; i < items.length; i++) {
            items[i].classList.add("visible");
        }
        return items.length;
    }
    var observer = new IntersectionObserver(function (entries) {
        for (var j = 0; j < entries.length; j++) {
            if (entries[j].isIntersecting) {
                entries[j].target.classList.add("visible");
                observer.unobserve(entries[j].target);
            }
        }
    }, { threshold: 0.12 });
    for (var k = 0; k < items.length; k++) {
        items[k].classList.add("reveal");
        observer.observe(items[k]);
    }
    return items.length;
}

if (toggleBtn && menu) {
    addAccessibility();

    toggleBtn.addEventListener("click", function () {
        setMenu(!menu.classList.contains("open"));
    });

    // close the menu after choosing a link
    menu.addEventListener("click", function (e) {
        if (e.target.tagName === "A") {
            setMenu(false);
        }
    });

    // close with the Escape key
    document.addEventListener("keydown", function (e) {
        if (e.key === "Escape") {
            setMenu(false);
        }
    });
}

// Add the class "scrolled" to the navbar when the page is scrolled down. Returns the new state.
function updateNavbar() {
    var navbar = document.getElementById("navbar");
    var scrolled = window.scrollY > 40;
    navbar.classList.toggle("scrolled", scrolled);
    return scrolled;
}

window.addEventListener("scroll", updateNavbar);
updateNavbar();

revealOnScroll(".featured, .continents, .purposes, .steps-band, .stats-band, .country-info, .cta-band, .about-grid, .agencies, .countries");
