using Microsoft.EntityFrameworkCore;
using UTRIQ.SiteCheck.Core.Models;

namespace UTRIQ.SiteCheck.Infrastructure.Data;

public sealed class ScanRow
{
    public Guid Id { get; set; }
    public string Url { get; set; } = "";
    public ScanState State { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; }
    public DateTimeOffset? StartedAtUtc { get; set; }
    public DateTimeOffset? CompletedAtUtc { get; set; }
    public string? Error { get; set; }
    public string? ReportJson { get; set; }
}

public sealed class SiteCheckDbContext(DbContextOptions<SiteCheckDbContext> options) : DbContext(options)
{
    public DbSet<ScanRow> Scans => Set<ScanRow>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var scan = modelBuilder.Entity<ScanRow>();
        scan.HasKey(x => x.Id);
        scan.Property(x => x.State).HasConversion<string>().HasMaxLength(20);
        scan.Property(x => x.Url).HasMaxLength(2048).IsRequired();
        scan.Property(x => x.Error).HasMaxLength(500);
        scan.Property(x => x.CreatedAtUtc)
    .HasConversion(
        value => value.UtcDateTime.Ticks,
        value => new DateTimeOffset(value, TimeSpan.Zero));

scan.HasIndex(x => x.CreatedAtUtc);
    }
}

