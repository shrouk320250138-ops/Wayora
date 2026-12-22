using System.Text.RegularExpressions;
using Wayora.Dtos;

namespace Wayora.Validation;

/// <summary>
/// Server-side validation of the contact form.
/// The browser checks the same rules (wwwroot/js/validation.js), but a visitor can turn
/// JavaScript off or send a request directly, so the server always checks again.
/// </summary>
public static partial class ContactValidator
{
    public const int NameMin = 2, NameMax = 60, EmailMax = 120, MessageMin = 10, MessageMax = 1000;

    // letters of any language, then letters, spaces, dot, apostrophe or dash
    [GeneratedRegex(@"^\p{L}[\p{L} .'-]*$")]
    private static partial Regex NameRegex();

    // text@text.text (no spaces)
    [GeneratedRegex(@"^[^\s@]+@[^\s@]+\.[^\s@]{2,}$")]
    private static partial Regex EmailRegex();

    /// <summary>
    /// Cleans the form (trims, removes HTML tags) and returns the error messages by field name.
    /// An empty dictionary means the form is valid.
    /// </summary>
    public static Dictionary<string, string> Validate(ContactForm form)
    {
        form.Name = AllowedValues.CleanText(form.Name, 200);
        form.Email = AllowedValues.CleanText(form.Email, 200);
        form.Message = (form.Message ?? "").Replace("<", "").Replace(">", "").Trim();

        var errors = new Dictionary<string, string>();

        if (form.Name.Length == 0)
            errors["name"] = "Please enter your name.";
        else if (form.Name.Length < NameMin || form.Name.Length > NameMax)
            errors["name"] = $"Your name must be between {NameMin} and {NameMax} characters.";
        else if (!NameRegex().IsMatch(form.Name))
            errors["name"] = "Your name can only contain letters, spaces, dots, apostrophes and dashes.";

        if (form.Email.Length == 0)
            errors["email"] = "Please enter your email address.";
        else if (form.Email.Length > EmailMax || !EmailRegex().IsMatch(form.Email))
            errors["email"] = "Please enter a valid email address, like name@example.com.";

        if (form.Message.Length == 0)
            errors["message"] = "Please write your message.";
        else if (form.Message.Length < MessageMin)
            errors["message"] = $"Your message is too short (at least {MessageMin} characters).";
        else if (form.Message.Length > MessageMax)
            errors["message"] = $"Your message is too long (maximum {MessageMax} characters).";

        return errors;
    }
}
