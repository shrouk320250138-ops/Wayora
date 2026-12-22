namespace Wayora.Models;

/// <summary>An organization that helps people travel, study or work abroad (table: Agencies).</summary>
public class Agency
{
    public int Id { get; set; }
    public string Slug { get; set; } = "";
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";           // Study abroad, Scholarships, Exchange programs, Work abroad
    public string Location { get; set; } = "";
    public string Tagline { get; set; } = "";
    public string About { get; set; } = "";
    public string Logo { get; set; } = "";
    public string Website { get; set; } = "";        // official website (checked)

    public List<AgencyTag> Tags { get; set; } = new();
    public List<AgencyService> Services { get; set; } = new();
    public List<AgencyCountry> AgencyCountries { get; set; } = new();
}

/// <summary>A short label used by the filter chips (table: AgencyTags).</summary>
public class AgencyTag
{
    public int Id { get; set; }
    public int AgencyId { get; set; }
    public string Tag { get; set; } = "";
    public Agency? Agency { get; set; }
}

/// <summary>A service the organization offers (table: AgencyServices).</summary>
public class AgencyService
{
    public int Id { get; set; }
    public int AgencyId { get; set; }
    public string Service { get; set; } = "";
    public Agency? Agency { get; set; }
}

/// <summary>Many-to-many link between agencies and countries (table: AgencyCountries).</summary>
public class AgencyCountry
{
    public int AgencyId { get; set; }
    public int CountryId { get; set; }
    public Agency? Agency { get; set; }
    public Country? Country { get; set; }
}
