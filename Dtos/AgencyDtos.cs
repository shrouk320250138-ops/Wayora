namespace Wayora.Dtos;

/// <summary>Filters sent by the agencies page (already cleaned by the controller).</summary>
public class AgencyQuery
{
    public string Text { get; set; } = "";
    public string Tag { get; set; } = "";
    public string Country { get; set; } = "";
}

/// <summary>Agency card (list page, also used for the XML answer).</summary>
public class AgencyCardDto
{
    public string Slug { get; set; } = "";
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public string Location { get; set; } = "";
    public string Tagline { get; set; } = "";
    public string Logo { get; set; } = "";
    public string Website { get; set; } = "";
    public List<string> Tags { get; set; } = new();
    public List<LinkDto> Countries { get; set; } = new();
}

/// <summary>Full agency profile.</summary>
public class AgencyDetailsDto
{
    public string Slug { get; set; } = "";
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public string Location { get; set; } = "";
    public string Tagline { get; set; } = "";
    public string About { get; set; } = "";
    public string Logo { get; set; } = "";
    public string Website { get; set; } = "";
    public List<string> Tags { get; set; } = new();
    public List<string> Services { get; set; } = new();
    public List<LinkDto> Countries { get; set; } = new();
}

/// <summary>The contact form fields (nullable, so missing fields reach our own validator).</summary>
public class ContactForm
{
    public string? Name { get; set; }
    public string? Email { get; set; }
    public string? Message { get; set; }
    public string? Website { get; set; }     // hidden spam trap: people leave it empty
}
