using System.Text.Json.Serialization;

namespace Wayora.Dtos;

/// <summary>Filters sent by the countries / search pages (already cleaned by the controller).</summary>
public class CountryQuery
{
    public string Text { get; set; } = "";
    public List<string> Purposes { get; set; } = new();
    public string Continent { get; set; } = "all";
    public string Sort { get; set; } = "name";
    public int Page { get; set; } = 1;
    public int PerPage { get; set; } = 6;
}

/// <summary>One page of results.</summary>
public record PagedResult<T>(int Total, int Page, int Pages, List<T> Items);

/// <summary>Small country card (list pages).</summary>
public class CountryCardDto
{
    public string Slug { get; set; } = "";
    public string Name { get; set; } = "";
    public string Continent { get; set; } = "";
    public string Flag { get; set; } = "";
    public string Image { get; set; } = "";
    [JsonPropertyName("short")]
    public string Short { get; set; } = "";
    public string Capital { get; set; } = "";
    public double Rating { get; set; }
    public int Budget { get; set; }
    public List<string> Purposes { get; set; } = new();
}

public record AttractionDto(string Name, string Icon);
public record ResourceDto(string Title, string Url, string Kind);
public record LinkDto(string Slug, string Name);
public record OpportunityRow(string Category, string Description);
public record CountDto(string Key, int Count);

/// <summary>Everything the country details page shows.</summary>
public class CountryDetailsDto
{
    public string Slug { get; set; } = "";
    public string Name { get; set; } = "";
    public string Continent { get; set; } = "";
    public string Flag { get; set; } = "";
    public string Image { get; set; } = "";
    public string Tagline { get; set; } = "";
    public string Capital { get; set; } = "";
    public string Language { get; set; } = "";
    public string Currency { get; set; } = "";
    public string BestTime { get; set; } = "";
    public string Visa { get; set; } = "";
    public string Timezone { get; set; } = "";
    public double Rating { get; set; }
    public int Budget { get; set; }
    public List<string> Purposes { get; set; } = new();
    public List<AttractionDto> Attractions { get; set; } = new();
    public List<ResourceDto> Resources { get; set; } = new();
    public List<LinkDto> Agencies { get; set; } = new();

    /// <summary>Rows read from the database; not sent to the browser.</summary>
    [JsonIgnore]
    public List<OpportunityRow> OpportunityRows { get; set; } = new();

    /// <summary>Sent to the browser as { "tourism": [...], "study": [...], "work": [...] }.</summary>
    public Dictionary<string, List<string>> Opportunities { get; set; } = new();

    /// <summary>Put the opportunity rows into the three groups.</summary>
    public void GroupOpportunities()
    {
        Opportunities = new Dictionary<string, List<string>>
        {
            ["tourism"] = new(),
            ["study"] = new(),
            ["work"] = new(),
        };
        foreach (var row in OpportunityRows)
        {
            if (Opportunities.TryGetValue(row.Category, out var list))
            {
                list.Add(row.Description);
            }
        }
    }
}

/// <summary>Numbers for the statistics boxes.</summary>
public class StatsDto
{
    public int Countries { get; set; }
    public int Agencies { get; set; }
    public int Links { get; set; }
    public List<CountDto> Continents { get; set; } = new();
    public List<CountDto> Purposes { get; set; } = new();
}
