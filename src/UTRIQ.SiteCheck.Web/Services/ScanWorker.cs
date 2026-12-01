using UTRIQ.SiteCheck.Core.Contracts;
using UTRIQ.SiteCheck.Core.Models;

namespace UTRIQ.SiteCheck.Web.Services;

public sealed class ScanWorker(IServiceProvider provider, ScanJobQueue queue,
    ILogger<ScanWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var id in queue.ReadAllAsync(stoppingToken))
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(stoppingToken);
            timeout.CancelAfter(TimeSpan.FromSeconds(45));
            using var scope = provider.CreateScope();
            var repo = scope.ServiceProvider.GetRequiredService<IScanRepository>();
            var scanner = scope.ServiceProvider.GetRequiredService<ISeoScanner>();
            try
            {
                var entry = await repo.GetAsync(id, stoppingToken);
                if (entry is null || entry.State != ScanState.Queued) continue;
                entry.State = ScanState.Running;
                entry.StartedAtUtc = DateTimeOffset.UtcNow;
                await repo.SaveAsync(entry, stoppingToken);
                var report = await scanner.ScanAsync(entry.Id, entry.Url, timeout.Token);
                entry.Report = report;
                entry.State = ScanState.Completed;
                entry.CompletedAtUtc = DateTimeOffset.UtcNow;
                await repo.SaveAsync(entry, stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested) { break; }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Site scan {ScanId} failed", id);
                try
                {
                    var entry = await repo.GetAsync(id, stoppingToken);
                    if (entry is null) continue;
                    entry.State = ScanState.Failed;
                    entry.CompletedAtUtc = DateTimeOffset.UtcNow;
                    entry.Error = ex switch
                    {
                        ScanException => ex.Message,
                        OperationCanceledException => "Scan timed out (45-second limit).",
                        HttpRequestException => "Target could not be reached securely.",
                        _ => "Scan failed. Check the target URL and try again."
                    };
                    await repo.SaveAsync(entry, stoppingToken);
                }
                catch (Exception saveEx)
                { logger.LogError(saveEx, "Unable to persist scan failure {ScanId}", id); }
            }
        }
    }
}
