// =========================================================
// Wayora - contact.js  (used in contact.html only)
// 1) checks the form in the browser (js/validation.js)
// 2) sends it with AJAX (fetch + FormData) to the ASP.NET API (api/contact)
// 3) shows the answer (JSON) or the errors found by the server
// Needs: utils.js and validation.js loaded before this file.
// =========================================================

var form = document.getElementById("contact-form");
var statusBox = document.getElementById("form-status");
var submitBtn = document.getElementById("contact-submit");
var fieldNames = ["name", "email", "message"];

// show or clear the error text under a field
function setError(id, text) {
    document.getElementById("err-" + id).textContent = text;
    document.getElementById(id).classList.toggle("invalid", text !== "");
}

// show the green / red message under the button
function showStatus(text, isError) {
    statusBox.textContent = text;
    statusBox.classList.toggle("error", isError);
    setHidden(statusBox, false);
}

// read the three values from the form
function readValues() {
    return {
        name: document.getElementById("name").value,
        email: document.getElementById("email").value,
        message: document.getElementById("message").value
    };
}

// check ONE field (used when the visitor leaves the field)
function checkField(id) {
    var checks = { name: validateName, email: validateEmail, message: validateMessage };
    setError(id, checks[id](document.getElementById(id).value));
}

// show the errors object { name: "...", ... } under the fields
function showErrors(errors) {
    for (var i = 0; i < fieldNames.length; i++) {
        setError(fieldNames[i], errors[fieldNames[i]] || "");
    }
}

// send the form to the ASP.NET API
function sendForm() {
    submitBtn.disabled = true;
    return requestJSON(form.getAttribute("action"), {
        method: "POST",
        headers: { "X-Requested-With": "XMLHttpRequest" },
        body: new FormData(form)
    }).then(function (data) {
        showErrors({});
        showStatus(data.message, false);
        form.reset();
        updateCounter();
    }).catch(function (error) {
        if (error.details) {
            showErrors(error.details);          // errors found by the server (C#)
        }
        showStatus(error.message, true);
    }).then(function () {
        submitBtn.disabled = false;
    });
}

if (form) {
    form.noValidate = true;                      // we show our own friendly messages
    setPlaceholders({ name: "Your Name", email: "Your Email", message: "Your Message" });
    document.getElementById("message").maxLength = LIMITS.messageMax;

    // live character counter under the message
    var messageBox = document.getElementById("message");
    var counter = document.getElementById("message-count");
    var updateCounter = function () {
        counter.textContent = messageBox.value.length + " / " + LIMITS.messageMax;
    };
    messageBox.addEventListener("input", updateCounter);
    updateCounter();

    // live check when the visitor leaves a field
    for (var i = 0; i < fieldNames.length; i++) {
        document.getElementById(fieldNames[i]).addEventListener("blur", (function (id) {
            return function () { checkField(id); };
        })(fieldNames[i]));
    }

    form.addEventListener("submit", function (e) {
        e.preventDefault();                       // stay on the page
        var errors = validateContactForm(readValues());
        showErrors(errors);

        if (hasNoErrors(errors)) {
            sendForm();
        } else {
            showStatus("Please fix the highlighted fields.", true);
        }
    });

    // when JavaScript was off, the server sends the visitor back with ?status=ok or ?status=error
    var returned = getParam("status");
    if (returned === "ok") {
        showStatus("Thank you! Your message was sent. We will get back to you soon.", false);
    } else if (returned === "error") {
        showStatus("Your message was not sent. Please check the fields and try again.", true);
    }
}
