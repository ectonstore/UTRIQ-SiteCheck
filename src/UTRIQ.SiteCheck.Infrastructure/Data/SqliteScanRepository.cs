using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.EntityFrameworkCore;
using UTRIQ.SiteCheck.Core.Contracts;
using UTRIQ.SiteCheck.Core.Models;

namespace UTRIQ.SiteCheck.Infrastructure.Data;

public sealed class SqliteScanRepository(IDbContextFactory<SiteCheckDbContext> factory) : IScanRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) }
    };

    public async Task CreateAsync(ScanEntry entry, CancellationToken token)
    {
        await using var db = await factory.CreateDbContextAsync(token);
        db.Scans.Add(ToRow(entry));
        await db.SaveChangesAsync(token);
    }

    public async Task SaveAsync(ScanEntry entry, CancellationToken token)
    {
        await using var db = await factory.CreateDbContextAsync(token);
        var row = await db.Scans.FindAsync([entry.Id], token);
        if (row is null) throw new InvalidOperationException("Scan record not found.");
        row.Url = entry.Url;
        row.State = entry.State;
        row.StartedAtUtc = entry.StartedAtUtc;
        row.CompletedAtUtc = entry.CompletedAtUtc;
        row.Error = entry.Error;
        row.ReportJson = entry.Report is null ? null : JsonSerializer.Serialize(entry.Report, JsonOptions);
        await db.SaveChangesAsync(token);
    }

    public async Task<ScanEntry?> GetAsync(Guid id, CancellationToken token)
    {
        await using var db = await factory.CreateDbContextAsync(token);
        var row = await db.Scans.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id, token);
        return row is null ? null : FromRow(row);
    }

    public async Task<IReadOnlyList<ScanEntry>> RecentAsync(int count, CancellationToken token)
    {
        await using var db = await factory.CreateDbContextAsync(token);
        var rows = await db.Scans.AsNoTracking()
            .OrderByDescending(x => x.CreatedAtUtc).Take(Math.Clamp(count, 1, 50))
            .ToListAsync(token);
        return rows.Select(FromRow).ToList();
    }

    private static ScanRow ToRow(ScanEntry e) => new()
    {
        Id = e.Id, Url = e.Url, State = e.State, CreatedAtUtc = e.CreatedAtUtc,
        StartedAtUtc = e.StartedAtUtc, CompletedAtUtc = e.CompletedAtUtc,
        Error = e.Error, ReportJson = e.Report is null ? null : JsonSerializer.Serialize(e.Report, JsonOptions)
    };

    private static ScanEntry FromRow(ScanRow r) => new()
    {
        Id = r.Id, Url = r.Url, State = r.State, CreatedAtUtc = r.CreatedAtUtc,
        StartedAtUtc = r.StartedAtUtc, CompletedAtUtc = r.CompletedAtUtc,
        Error = r.Error,
        Report = r.ReportJson is null ? null : JsonSerializer.Deserialize<ScanReport>(r.ReportJson, JsonOptions)
    };
}
