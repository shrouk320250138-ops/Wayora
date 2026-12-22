using Microsoft.AspNetCore.Mvc;
using Wayora.Dtos;
using Wayora.Services;
using Wayora.Validation;

namespace Wayora.Controllers;

/// <summary>Countries API (JSON). Used by the home, countries, search and country pages.</summary>
[ApiController]
[Route("api/countries")]
public class CountriesController : ControllerBase
{
    private readonly WayoraRepository _repo;

    public CountriesController(WayoraRepository repo)
    {
        _repo = repo;
    }

    /// <summary>GET api/countries?q=jap&amp;purpose=study&amp;continent=asia&amp;sort=rating&amp;page=1&amp;per_page=6</summary>
    [HttpGet]
    public async Task<IActionResult> Search(
        [FromQuery] string? q,
        [FromQuery] string[]? purpose,
        [FromQuery] string? continent,
        [FromQuery] string? sort,
        [FromQuery] int? page,
        [FromQuery(Name = "per_page")] int? perPage)
    {
        var query = new CountryQuery
        {
            Text = AllowedValues.CleanText(q, 60),
            Purposes = (purpose ?? Array.Empty<string>()).Where(p => AllowedValues.Purposes.Contains(p)).Distinct().ToList(),
            Continent = AllowedValues.Pick(continent, AllowedValues.Continents, AllowedValues.All),
            Sort = AllowedValues.Pick(sort, AllowedValues.Sorts, "name"),
            Page = AllowedValues.Clamp(page, 1, 1, 1000),
            PerPage = AllowedValues.Clamp(perPage, 6, 1, 30),
        };

        var result = await _repo.SearchCountriesAsync(query);
        return Ok(new { success = true, total = result.Total, page = result.Page, pages = result.Pages, items = result.Items });
    }

    /// <summary>GET api/countries/japan</summary>
    [HttpGet("{slug}")]
    public async Task<IActionResult> Details(string slug)
    {
        if (!AllowedValues.IsValidSlug(slug))
        {
            return BadRequest(new { success = false, error = "Invalid country name." });
        }
        var country = await _repo.GetCountryAsync(slug);
        if (country == null)
        {
            return NotFound(new { success = false, error = "Country not found." });
        }
        return Ok(new { success = true, country });
    }
}
