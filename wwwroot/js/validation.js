// =========================================================
// Wayora - validation.js  (client-side validation, loaded before contact.js)
// Each function checks ONE value and returns an error message,
// or an empty string "" when the value is correct.
// The ASP.NET server checks the same rules again (Validation/ContactValidator.cs).
// =========================================================

// Regular expressions
var NAME_PATTERN = /^[\p{L}][\p{L} .'-]*$/u;           // letters, spaces, . ' -
var EMAIL_PATTERN = /^[^\s@]+@[^\s@]+\.[^\s@]{2,}$/;   // text@text.text

// Limits (same numbers as the database columns)
var LIMITS = { nameMin: 2, nameMax: 60, emailMax: 120, messageMin: 10, messageMax: 1000 };

// true when a value is empty or only spaces
function isEmpty(value) {
    return String(value).trim() === "";
}

function validateName(value) {
    var name = String(value).trim();
    if (isEmpty(name)) {
        return "Please enter your name.";
    }
    if (name.length < LIMITS.nameMin || name.length > LIMITS.nameMax) {
        return "Your name must be between " + LIMITS.nameMin + " and " + LIMITS.nameMax + " characters.";
    }
    if (!NAME_PATTERN.test(name)) {
        return "Your name can only contain letters, spaces, dots, apostrophes and dashes.";
    }
    return "";
}

function validateEmail(value) {
    var email = String(value).trim();
    if (isEmpty(email)) {
        return "Please enter your email address.";
    }
    if (email.length > LIMITS.emailMax || !EMAIL_PATTERN.test(email)) {
        return "Please enter a valid email address, like name@example.com.";
    }
    return "";
}

function validateMessage(value) {
    var message = String(value).trim();
    if (isEmpty(message)) {
        return "Please write your message.";
    }
    if (message.length < LIMITS.messageMin) {
        return "Your message is too short (at least " + LIMITS.messageMin + " characters).";
    }
    if (message.length > LIMITS.messageMax) {
        return "Your message is too long (maximum " + LIMITS.messageMax + " characters).";
    }
    return "";
}

// Check the whole form. Returns an object like { name: "...", email: "" }
function validateContactForm(values) {
    return {
        name: validateName(values.name),
        email: validateEmail(values.email),
        message: validateMessage(values.message)
    };
}

// true when no field has an error message
function hasNoErrors(errors) {
    for (var field in errors) {
        if (errors[field] !== "") {
            return false;
        }
    }
    return true;
}
