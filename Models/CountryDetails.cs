namespace Wayora.Models;

/// <summary>A purpose that fits a country: tourism, study, work or other (table: CountryPurposes).</summary>
public class CountryPurpose
{
    public int CountryId { get; set; }
    public string Purpose { get; set; } = "";
    public Country? Country { get; set; }
}

/// <summary>A famous place in a country (table: Attractions).</summary>
public class Attraction
{
    public int Id { get; set; }
    public int CountryId { get; set; }
    public string Name { get; set; } = "";
    public string Icon { get; set; } = "";
    public Country? Country { get; set; }
}

/// <summary>One line of tourism / study / work information (table: Opportunities).</summary>
public class Opportunity
{
    public int Id { get; set; }
    public int CountryId { get; set; }
    public string Category { get; set; } = "";       // tourism, study, work
    public string Description { get; set; } = "";
    public Country? Country { get; set; }
}

/// <summary>An official website for a country (table: CountryResources).</summary>
public class CountryResource
{
    public int Id { get; set; }
    public int CountryId { get; set; }
    public string Title { get; set; } = "";
    public string Url { get; set; } = "";
    public string Kind { get; set; } = "";           // tourism, study, visa, work
    public Country? Country { get; set; }
}
