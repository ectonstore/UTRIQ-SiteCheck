using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using UTRIQ.SiteCheck.Core.Models;
using UTRIQ.SiteCheck.Infrastructure.Data;

namespace UTRIQ.SiteCheck.IntegrationTests;

public sealed class SqliteRepositoryTests
{
    [Fact]
    public async Task Persists_and_reads_complete_scan_report_using_real_sqlite()
    {
        await using var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        var options = new DbContextOptionsBuilder<SiteCheckDbContext>().UseSqlite(connection).Options;
        await using (var db = new SiteCheckDbContext(options))
            await db.Database.EnsureCreatedAsync();
        var repository = new SqliteScanRepository(new PooledDbContextFactory<SiteCheckDbContext>(options));
        var entry = new ScanEntry { Id = Guid.NewGuid(), Url = "https://example.org/" };
        await repository.CreateAsync(entry, CancellationToken.None);
        entry.State = ScanState.Completed;
        entry.Report = new ScanReport { Id = entry.Id, FinalUrl = entry.Url,
            Issues = [new SeoIssue("TITLE_MISSING", IssueSeverity.Critical, "Missing title", "Impact", "Fix")] };
        await repository.SaveAsync(entry, CancellationToken.None);
        var restored = await repository.GetAsync(entry.Id, CancellationToken.None);
        Assert.NotNull(restored);
        Assert.Equal(ScanState.Completed, restored.State);
        Assert.Equal("TITLE_MISSING", Assert.Single(restored.Report!.Issues).Code);
        Assert.Single(await repository.RecentAsync(10, CancellationToken.None));
    }
}
