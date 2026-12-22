using Wayora.Dtos;
using Wayora.Models;
using Wayora.Validation;

namespace Wayora.Services;

/// <summary>
/// All the questions the website asks the database (search, filters, details, statistics, messages).
/// Each method does one job and returns DTOs (the exact data the browser needs).
/// </summary>
public class WayoraRepository
{
    private readonly IDataStore _store;

    public WayoraRepository(IDataStore store)
    {
        _store = store;
    }

    // ---------------------------------------------------------------- countries

    /// <summary>Search + filter + sort + paginate countries.</summary>
    public async Task<PagedResult<CountryCardDto>> SearchCountriesAsync(CountryQuery query)
    {
        IQueryable<Country> countries = _store.Countries;

        if (query.Text.Length > 0)
        {
            string text = query.Text.ToLower();
            countries = countries.Where(c => c.Name.ToLower().Contains(text)
                                          || c.Slug.Contains(text)
                                          || c.Capital.ToLower().Contains(text));
        }
        if (query.Continent != AllowedValues.All)
        {
            countries = countries.Where(c => c.Continent == query.Continent);
        }
        if (query.Purposes.Count > 0)
        {
            List<string> purposes = query.Purposes;
            countries = countries.Where(c => c.Purposes.Any(p => purposes.Contains(p.Purpose)));
        }

        int total = await _store.CountAsync(countries);
        int pages = Math.Max(1, (int)Math.Ceiling(total / (double)query.PerPage));
        int page = Math.Min(query.Page, pages);

        countries = query.Sort switch
        {
            "rating" => countries.OrderByDescending(c => c.Rating).ThenBy(c => c.Name),
            "budget" => countries.OrderBy(c => c.BudgetUsd).ThenBy(c => c.Name),
            _ => countries.OrderBy(c => c.Name),
        };

        var items = await _store.ToListAsync(countries
            .Skip((page - 1) * query.PerPage)
            .Take(query.PerPage)
            .Select(c => new CountryCardDto
            {
                Slug = c.Slug,
                Name = c.Name,
                Continent = c.Continent,
                Flag = c.FlagCode,
                Image = c.Image,
                Short = c.ShortDescription,
                Capital = c.Capital,
                Rating = c.Rating,
                Budget = c.BudgetUsd,
                Purposes = c.Purposes.OrderBy(p => p.Purpose).Select(p => p.Purpose).ToList(),
            }));

        return new PagedResult<CountryCardDto>(total, page, pages, items);
    }

    /// <summary>One country with everything the details page shows, or null.</summary>
    public async Task<CountryDetailsDto?> GetCountryAsync(string slug)
    {
        var country = await _store.FirstOrDefaultAsync(_store.Countries
            .Where(c => c.Slug == slug)
            .Select(c => new CountryDetailsDto
            {
                Slug = c.Slug,
                Name = c.Name,
                Continent = c.Continent,
                Flag = c.FlagCode,
                Image = c.Image,
                Tagline = c.Tagline,
                Capital = c.Capital,
                Language = c.Language,
                Currency = c.Currency,
                BestTime = c.BestTime,
                Visa = c.Visa,
                Timezone = c.TimeZone,
                Rating = c.Rating,
                Budget = c.BudgetUsd,
                Purposes = c.Purposes.OrderBy(p => p.Purpose).Select(p => p.Purpose).ToList(),
                Attractions = c.Attractions.OrderBy(a => a.Id).Select(a => new AttractionDto(a.Name, a.Icon)).ToList(),
                OpportunityRows = c.Opportunities.OrderBy(o => o.Id).Select(o => new OpportunityRow(o.Category, o.Description)).ToList(),
                Resources = c.Resources.OrderBy(r => r.Id).Select(r => new ResourceDto(r.Title, r.Url, r.Kind)).ToList(),
                Agencies = c.AgencyCountries.OrderBy(ac => ac.Agency!.Name)
                    .Select(ac => new LinkDto(ac.Agency!.Slug, ac.Agency.Name)).ToList(),
            }));

        country?.GroupOpportunities();
        return country;
    }

    /// <summary>Numbers for the home, purpose and about pages.</summary>
    public async Task<StatsDto> GetStatsAsync()
    {
        var continents = await _store.ToListAsync(_store.Countries
            .GroupBy(c => c.Continent)
            .Select(g => new CountDto(g.Key, g.Count())));

        var purposes = await _store.ToListAsync(_store.CountryPurposes
            .GroupBy(p => p.Purpose)
            .Select(g => new CountDto(g.Key, g.Count())));

        return new StatsDto
        {
            Countries = await _store.CountAsync(_store.Countries),
            Agencies = await _store.CountAsync(_store.Agencies),
            Links = await _store.CountAsync(_store.Countries.SelectMany(c => c.Resources)),
            Continents = continents.OrderByDescending(c => c.Count).ThenBy(c => c.Key).ToList(),
            Purposes = purposes.OrderByDescending(p => p.Count).ThenBy(p => p.Key).ToList(),
        };
    }

    // ---------------------------------------------------------------- agencies

    /// <summary>Agencies filtered by text, tag and country.</summary>
    public async Task<List<AgencyCardDto>> GetAgenciesAsync(AgencyQuery query)
    {
        IQueryable<Agency> agencies = _store.Agencies;

        if (query.Text.Length > 0)
        {
            string text = query.Text.ToLower();
            agencies = agencies.Where(a => a.Name.ToLower().Contains(text)
                                        || a.Location.ToLower().Contains(text)
                                        || a.Type.ToLower().Contains(text)
                                        || a.Tags.Any(t => t.Tag.ToLower().Contains(text))
                                        || a.Services.Any(s => s.Service.ToLower().Contains(text))
                                        || a.AgencyCountries.Any(ac => ac.Country!.Name.ToLower().Contains(text)));
        }
        if (query.Tag.Length > 0)
        {
            string tag = query.Tag;
            agencies = agencies.Where(a => a.Tags.Any(t => t.Tag == tag));
        }
        if (query.Country.Length > 0)
        {
            string country = query.Country;
            agencies = agencies.Where(a => a.AgencyCountries.Any(ac => ac.Country!.Slug == country));
        }

        return await _store.ToListAsync(agencies
            .OrderBy(a => a.Name)
            .Select(a => new AgencyCardDto
            {
                Slug = a.Slug,
                Name = a.Name,
                Type = a.Type,
                Location = a.Location,
                Tagline = a.Tagline,
                Logo = a.Logo,
                Website = a.Website,
                Tags = a.Tags.OrderBy(t => t.Id).Select(t => t.Tag).ToList(),
                Countries = a.AgencyCountries.OrderBy(ac => ac.Country!.Name)
                    .Select(ac => new LinkDto(ac.Country!.Slug, ac.Country.Name)).ToList(),
            }));
    }

    /// <summary>One agency profile, or null.</summary>
    public Task<AgencyDetailsDto?> GetAgencyAsync(string slug)
    {
        return _store.FirstOrDefaultAsync(_store.Agencies
            .Where(a => a.Slug == slug)
            .Select(a => new AgencyDetailsDto
            {
                Slug = a.Slug,
                Name = a.Name,
                Type = a.Type,
                Location = a.Location,
                Tagline = a.Tagline,
                About = a.About,
                Logo = a.Logo,
                Website = a.Website,
                Tags = a.Tags.OrderBy(t => t.Id).Select(t => t.Tag).ToList(),
                Services = a.Services.OrderBy(s => s.Id).Select(s => s.Service).ToList(),
                Countries = a.AgencyCountries.OrderBy(ac => ac.Country!.Name)
                    .Select(ac => new LinkDto(ac.Country!.Slug, ac.Country.Name)).ToList(),
            }));
    }

    // ---------------------------------------------------------------- messages

    /// <summary>Save a contact message that already passed ContactValidator.</summary>
    public Task SaveMessageAsync(ContactForm form)
    {
        return _store.AddMessageAsync(new Message
        {
            Name = form.Name!,
            Email = form.Email!,
            Body = form.Message!,
            CreatedAt = DateTime.UtcNow,
        });
    }
}
