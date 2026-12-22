namespace Wayora.Models;

/// <summary>A country shown on WAYORA (table: Countries).</summary>
public class Country
{
    public int Id { get; set; }
    public string Slug { get; set; } = "";          // used in links: country.html?name=japan
    public string Name { get; set; } = "";
    public string Continent { get; set; } = "";     // europe, asia, africa, north-america, south-america, oceania
    public string FlagCode { get; set; } = "";      // file name in wwwroot/images/flags
    public string Image { get; set; } = "";
    public string ShortDescription { get; set; } = "";
    public string Tagline { get; set; } = "";
    public string Capital { get; set; } = "";
    public string Language { get; set; } = "";
    public string Currency { get; set; } = "";
    public string BestTime { get; set; } = "";
    public string Visa { get; set; } = "";
    public string TimeZone { get; set; } = "";
    public double Rating { get; set; }               // sample rating
    public int BudgetUsd { get; set; }               // estimated trip budget (sample value)

    public List<CountryPurpose> Purposes { get; set; } = new();
    public List<Attraction> Attractions { get; set; } = new();
    public List<Opportunity> Opportunities { get; set; } = new();
    public List<CountryResource> Resources { get; set; } = new();
    public List<AgencyCountry> AgencyCountries { get; set; } = new();
}
