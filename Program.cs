// =========================================================
// WAYORA - Find Your Way Beyond Borders
// ASP.NET Core (C#) + Entity Framework Core + SQL Server.
// The 9 XHTML pages live in wwwroot/ and talk to the API in Controllers/ with AJAX.
// =========================================================
using Microsoft.EntityFrameworkCore;
using Wayora.Data;
using Wayora.Services;
using Wayora.Web;

var builder = WebApplication.CreateBuilder(args);

// SQL Server connection (appsettings.json -> ConnectionStrings:WayoraDb)
// SplitQuery: a country with many lists (attractions, opportunities, links...) is read with
// a few small queries instead of one very large JOIN.
builder.Services.AddDbContext<WayoraDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("WayoraDb"),
        sql => sql.UseQuerySplittingBehavior(QuerySplittingBehavior.SplitQuery)));
builder.Services.AddScoped<IDataStore, EfDataStore>();
builder.Services.AddWayoraWeb();

var app = builder.Build();

// Create the database, the tables and the sample data the first time the site starts.
using (var scope = app.Services.CreateScope())
{
    try
    {
        var db = scope.ServiceProvider.GetRequiredService<WayoraDbContext>();
        if (db.Database.EnsureCreated())
        {
            app.Logger.LogInformation("WAYORA database created with the sample data.");
        }
    }
    catch (Exception ex)
    {
        app.Logger.LogError(ex, "Could not open or create the WAYORA database. Check the connection string in appsettings.json.");
    }
}

app.UseWayoraWeb();
app.Run();
