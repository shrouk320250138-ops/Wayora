using Wayora.Models;

namespace Wayora.Services;

/// <summary>
/// The tables the repository reads, and how to run a query.
/// The website uses EfDataStore (SQL Server). Keeping this small interface separate
/// makes the search / filter logic easy to test and to maintain.
/// </summary>
public interface IDataStore
{
    IQueryable<Country> Countries { get; }
    IQueryable<CountryPurpose> CountryPurposes { get; }
    IQueryable<Agency> Agencies { get; }

    Task<List<T>> ToListAsync<T>(IQueryable<T> query);
    Task<T?> FirstOrDefaultAsync<T>(IQueryable<T> query);
    Task<int> CountAsync<T>(IQueryable<T> query);
    Task AddMessageAsync(Message message);
}
