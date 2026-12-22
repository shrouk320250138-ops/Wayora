using System.Xml.Linq;
using Microsoft.AspNetCore.Mvc;
using Wayora.Dtos;
using Wayora.Services;
using Wayora.Validation;

namespace Wayora.Controllers;

/// <summary>
/// Agencies API.
///  - api/agencies/xml : the list as XML (read by the agencies page with DOMParser)
///  - api/agencies     : the same list as JSON
///  - api/agencies/{slug} : one profile as JSON
/// </summary>
[ApiController]
[Route("api/agencies")]
public class AgenciesController : ControllerBase
{
    private readonly WayoraRepository _repo;

    public AgenciesController(WayoraRepository repo)
    {
        _repo = repo;
    }

    private static AgencyQuery ReadQuery(string? q, string? tag, string? country) => new()
    {
        Text = AllowedValues.CleanText(q, 60),
        Tag = AllowedValues.Pick(tag, AllowedValues.AgencyTags, ""),
        Country = AllowedValues.IsValidSlug(country) ? country! : "",
    };

    /// <summary>GET api/agencies?q=&amp;tag=Study&amp;country=japan (JSON)</summary>
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? q, [FromQuery] string? tag, [FromQuery] string? country)
    {
        var items = await _repo.GetAgenciesAsync(ReadQuery(q, tag, country));
        return Ok(new { success = true, total = items.Count, items });
    }

    /// <summary>GET api/agencies/xml?q=&amp;tag=&amp;country= (XML)</summary>
    [HttpGet("xml")]
    public async Task<IActionResult> ListXml([FromQuery] string? q, [FromQuery] string? tag, [FromQuery] string? country)
    {
        var items = await _repo.GetAgenciesAsync(ReadQuery(q, tag, country));
        return Content(BuildAgenciesXml(items), "application/xml; charset=utf-8");
    }

    /// <summary>Build the XML document. XElement escapes special characters (&amp; &lt; &gt;) for us.</summary>
    public static string BuildAgenciesXml(List<AgencyCardDto> items)
    {
        var root = new XElement("agencies", new XAttribute("total", items.Count),
            items.Select(a => new XElement("agency",
                new XAttribute("id", a.Slug),
                new XElement("name", a.Name),
                new XElement("type", a.Type),
                new XElement("location", a.Location),
                new XElement("tagline", a.Tagline),
                new XElement("logo", a.Logo),
                new XElement("website", a.Website),
                new XElement("tags", a.Tags.Select(t => new XElement("tag", t))),
                new XElement("countries", a.Countries.Select(c =>
                    new XElement("country", new XAttribute("id", c.Slug), c.Name))))));

        return new XDocument(new XDeclaration("1.0", "utf-8", null), root).Declaration + "\n" + root;
    }

    /// <summary>GET api/agencies/british-council</summary>
    [HttpGet("{slug}")]
    public async Task<IActionResult> Details(string slug)
    {
        if (!AllowedValues.IsValidSlug(slug))
        {
            return BadRequest(new { success = false, error = "Invalid agency name." });
        }
        var agency = await _repo.GetAgencyAsync(slug);
        if (agency == null)
        {
            return NotFound(new { success = false, error = "Agency not found." });
        }
        return Ok(new { success = true, agency });
    }
}
