using Microsoft.EntityFrameworkCore;
using Wayora.Models;

namespace Wayora.Data;

/// <summary>
/// Entity Framework Core database context for SQL Server.
/// It describes the tables, keys and relationships, and the sample data (SeedData).
/// </summary>
public class WayoraDbContext : DbContext
{
    public WayoraDbContext(DbContextOptions<WayoraDbContext> options) : base(options)
    {
    }

    public DbSet<Country> Countries => Set<Country>();
    public DbSet<CountryPurpose> CountryPurposes => Set<CountryPurpose>();
    public DbSet<Attraction> Attractions => Set<Attraction>();
    public DbSet<Opportunity> Opportunities => Set<Opportunity>();
    public DbSet<CountryResource> CountryResources => Set<CountryResource>();
    public DbSet<Agency> Agencies => Set<Agency>();
    public DbSet<AgencyTag> AgencyTags => Set<AgencyTag>();
    public DbSet<AgencyService> AgencyServices => Set<AgencyService>();
    public DbSet<AgencyCountry> AgencyCountries => Set<AgencyCountry>();
    public DbSet<Message> Messages => Set<Message>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ----- Countries -----
        modelBuilder.Entity<Country>(e =>
        {
            e.ToTable("Countries");
            e.HasKey(c => c.Id);
            e.HasIndex(c => c.Slug).IsUnique();
            e.Property(c => c.Slug).HasMaxLength(40);
            e.Property(c => c.Name).HasMaxLength(80);
            e.Property(c => c.Continent).HasMaxLength(20);
            e.Property(c => c.FlagCode).HasMaxLength(4);
            e.Property(c => c.Image).HasMaxLength(120);
            e.Property(c => c.ShortDescription).HasMaxLength(160);
            e.Property(c => c.Tagline).HasMaxLength(160);
            e.Property(c => c.Capital).HasMaxLength(80);
            e.Property(c => c.Language).HasMaxLength(80);
            e.Property(c => c.Currency).HasMaxLength(80);
            e.Property(c => c.BestTime).HasMaxLength(80);
            e.Property(c => c.Visa).HasMaxLength(120);
            e.Property(c => c.TimeZone).HasMaxLength(40);
            e.HasData(SeedData.Countries);
        });

        modelBuilder.Entity<CountryPurpose>(e =>
        {
            e.ToTable("CountryPurposes");
            e.HasKey(p => new { p.CountryId, p.Purpose });
            e.Property(p => p.Purpose).HasMaxLength(20);
            e.HasOne(p => p.Country).WithMany(c => c.Purposes).HasForeignKey(p => p.CountryId).OnDelete(DeleteBehavior.Cascade);
            e.HasData(SeedData.CountryPurposes);
        });

        modelBuilder.Entity<Attraction>(e =>
        {
            e.ToTable("Attractions");
            e.HasKey(a => a.Id);
            e.Property(a => a.Name).HasMaxLength(80);
            e.Property(a => a.Icon).HasMaxLength(16);
            e.HasOne(a => a.Country).WithMany(c => c.Attractions).HasForeignKey(a => a.CountryId).OnDelete(DeleteBehavior.Cascade);
            e.HasData(SeedData.Attractions);
        });

        modelBuilder.Entity<Opportunity>(e =>
        {
            e.ToTable("Opportunities");
            e.HasKey(o => o.Id);
            e.Property(o => o.Category).HasMaxLength(20);
            e.Property(o => o.Description).HasMaxLength(160);
            e.HasOne(o => o.Country).WithMany(c => c.Opportunities).HasForeignKey(o => o.CountryId).OnDelete(DeleteBehavior.Cascade);
            e.HasData(SeedData.Opportunities);
        });

        modelBuilder.Entity<CountryResource>(e =>
        {
            e.ToTable("CountryResources");
            e.HasKey(r => r.Id);
            e.Property(r => r.Title).HasMaxLength(120);
            e.Property(r => r.Url).HasMaxLength(300);
            e.Property(r => r.Kind).HasMaxLength(20);
            e.HasOne(r => r.Country).WithMany(c => c.Resources).HasForeignKey(r => r.CountryId).OnDelete(DeleteBehavior.Cascade);
            e.HasData(SeedData.CountryResources);
        });

        // ----- Agencies -----
        modelBuilder.Entity<Agency>(e =>
        {
            e.ToTable("Agencies");
            e.HasKey(a => a.Id);
            e.HasIndex(a => a.Slug).IsUnique();
            e.Property(a => a.Slug).HasMaxLength(40);
            e.Property(a => a.Name).HasMaxLength(80);
            e.Property(a => a.Type).HasMaxLength(40);
            e.Property(a => a.Location).HasMaxLength(80);
            e.Property(a => a.Tagline).HasMaxLength(160);
            e.Property(a => a.About).HasMaxLength(600);
            e.Property(a => a.Logo).HasMaxLength(120);
            e.Property(a => a.Website).HasMaxLength(300);
            e.HasData(SeedData.Agencies);
        });

        modelBuilder.Entity<AgencyTag>(e =>
        {
            e.ToTable("AgencyTags");
            e.HasKey(t => t.Id);
            e.Property(t => t.Tag).HasMaxLength(40);
            e.HasOne(t => t.Agency).WithMany(a => a.Tags).HasForeignKey(t => t.AgencyId).OnDelete(DeleteBehavior.Cascade);
            e.HasData(SeedData.AgencyTags);
        });

        modelBuilder.Entity<AgencyService>(e =>
        {
            e.ToTable("AgencyServices");
            e.HasKey(s => s.Id);
            e.Property(s => s.Service).HasMaxLength(120);
            e.HasOne(s => s.Agency).WithMany(a => a.Services).HasForeignKey(s => s.AgencyId).OnDelete(DeleteBehavior.Cascade);
            e.HasData(SeedData.AgencyServices);
        });

        // many-to-many: agencies <-> countries
        modelBuilder.Entity<AgencyCountry>(e =>
        {
            e.ToTable("AgencyCountries");
            e.HasKey(ac => new { ac.AgencyId, ac.CountryId });
            e.HasOne(ac => ac.Agency).WithMany(a => a.AgencyCountries).HasForeignKey(ac => ac.AgencyId).OnDelete(DeleteBehavior.Cascade);
            e.HasOne(ac => ac.Country).WithMany(c => c.AgencyCountries).HasForeignKey(ac => ac.CountryId).OnDelete(DeleteBehavior.Cascade);
            e.HasData(SeedData.AgencyCountries);
        });

        // ----- Contact messages -----
        modelBuilder.Entity<Message>(e =>
        {
            e.ToTable("Messages");
            e.HasKey(m => m.Id);
            e.Property(m => m.Name).HasMaxLength(60);
            e.Property(m => m.Email).HasMaxLength(120);
            e.Property(m => m.Body).HasMaxLength(1000);
        });
    }
}
