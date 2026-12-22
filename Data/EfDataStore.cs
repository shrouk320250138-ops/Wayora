using Microsoft.EntityFrameworkCore;
using Wayora.Models;
using Wayora.Services;

namespace Wayora.Data;

/// <summary>
/// Gives the repository access to the SQL Server tables through Entity Framework Core.
/// EF Core always sends values as SQL parameters, so user input can never change the SQL (no SQL injection).
/// </summary>
public class EfDataStore : IDataStore
{
    private readonly WayoraDbContext _db;

    public EfDataStore(WayoraDbContext db)
    {
        _db = db;
    }

    // AsNoTracking: read-only queries are faster
    public IQueryable<Country> Countries => _db.Countries.AsNoTracking();
    public IQueryable<CountryPurpose> CountryPurposes => _db.CountryPurposes.AsNoTracking();
    public IQueryable<Agency> Agencies => _db.Agencies.AsNoTracking();

    public Task<List<T>> ToListAsync<T>(IQueryable<T> query) => query.ToListAsync();

    public Task<T?> FirstOrDefaultAsync<T>(IQueryable<T> query) => query.FirstOrDefaultAsync();

    public Task<int> CountAsync<T>(IQueryable<T> query) => query.CountAsync();

    public async Task AddMessageAsync(Message message)
    {
        _db.Messages.Add(message);
        await _db.SaveChangesAsync();
    }
}
