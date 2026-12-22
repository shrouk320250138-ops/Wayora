using Microsoft.AspNetCore.Mvc;
using Wayora.Services;

namespace Wayora.Controllers;

/// <summary>GET api/stats : numbers for the home, purpose and about pages (JSON).</summary>
[ApiController]
[Route("api/stats")]
public class StatsController : ControllerBase
{
    private readonly WayoraRepository _repo;

    public StatsController(WayoraRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var stats = await _repo.GetStatsAsync();
        return Ok(new { success = true, stats });
    }
}
