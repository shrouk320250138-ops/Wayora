using System.Text.RegularExpressions;

namespace Wayora.Validation;

/// <summary>
/// Fixed lists of values the server accepts, and helpers that clean query-string values.
/// Anything not in a list is replaced by a safe default.
/// </summary>
public static partial class AllowedValues
{
    public const string All = "all";

    public static readonly string[] Purposes = { "tourism", "study", "work", "other" };
    public static readonly string[] Continents = { "europe", "asia", "africa", "north-america", "south-america", "oceania" };
    public static readonly string[] Sorts = { "name", "rating", "budget" };
    public static readonly string[] AgencyTags = { "Study", "Scholarships", "Exchange", "Work" };

    // a slug is lowercase letters, numbers and dashes (example: "south-korea")
    [GeneratedRegex("^[a-z0-9-]{1,40}$")]
    private static partial Regex SlugRegex();

    [GeneratedRegex(@"\s+")]
    private static partial Regex SpacesRegex();

    [GeneratedRegex("<[^>]*>")]
    private static partial Regex TagsRegex();

    public static bool IsValidSlug(string? slug) => slug != null && SlugRegex().IsMatch(slug);

    /// <summary>Return the value if it is in the list, otherwise the default.</summary>
    public static string Pick(string? value, string[] allowed, string fallback)
        => value != null && allowed.Contains(value) ? value : fallback;

    /// <summary>Remove HTML tags and extra spaces, then cut to a maximum length.</summary>
    public static string CleanText(string? value, int maxLength)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return "";
        }
        string text = TagsRegex().Replace(value, "");
        text = SpacesRegex().Replace(text, " ").Trim();
        return text.Length > maxLength ? text[..maxLength] : text;
    }

    /// <summary>Keep a number between min and max (default when missing).</summary>
    public static int Clamp(int? value, int fallback, int min, int max)
        => value == null ? fallback : Math.Clamp(value.Value, min, max);
}
