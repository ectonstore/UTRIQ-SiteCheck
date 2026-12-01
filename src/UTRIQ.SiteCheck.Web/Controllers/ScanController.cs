using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using UTRIQ.SiteCheck.Core.Contracts;
using UTRIQ.SiteCheck.Core.Models;
using UTRIQ.SiteCheck.Core.Security;
using UTRIQ.SiteCheck.Web.Models;
using UTRIQ.SiteCheck.Web.Services;

namespace UTRIQ.SiteCheck.Web.Controllers;

[Route("scan")]
public sealed class ScanController(IScanRepository repo, ScanJobQueue queue) : Controller
{
    [HttpPost("start")]
    [ValidateAntiForgeryToken]
    [EnableRateLimiting("start-scan")]
    public async Task<IActionResult> Start(ScanInputModel model, CancellationToken token)
    {
        if (!ModelState.IsValid)
        {
            TempData["ScanError"] = "Please enter a valid URL (maximum 2048 characters).";
            return RedirectToAction("Index", "Home");
        }
        try { PublicUrlGuard.Parse(model.Url); }
        catch (ScanException ex)
        {
            TempData["ScanError"] = ex.Message;
            return RedirectToAction("Index", "Home");
        }
        var entry = new ScanEntry { Id = Guid.NewGuid(), Url = model.Url.Trim() };
        await repo.CreateAsync(entry, token);
        if (!queue.TryEnqueue(entry.Id))
        {
            entry.State = ScanState.Failed;
            entry.Error = "The scan queue is full. Please try again shortly.";
            entry.CompletedAtUtc = DateTimeOffset.UtcNow;
            await repo.SaveAsync(entry, token);
        }
        return RedirectToAction(nameof(Progress), new { id = entry.Id });
    }

    [HttpGet("progress/{id:guid}")]
    public async Task<IActionResult> Progress(Guid id, CancellationToken token)
    {
        var scan = await repo.GetAsync(id, token);
        return scan is null ? NotFound() : View(scan);
    }

    [HttpGet("status/{id:guid}")]
    public async Task<IActionResult> Status(Guid id, CancellationToken token)
    {
        var scan = await repo.GetAsync(id, token);
        if (scan is null) return NotFound();
        Response.Headers["Cache-Control"] = "no-store";
        return Json(new { state = scan.State.ToString().ToLowerInvariant(), error = scan.Error });
    }

    [HttpGet("result/{id:guid}")]
    public async Task<IActionResult> Result(Guid id, CancellationToken token)
    {
        var scan = await repo.GetAsync(id, token);
        return scan?.Report is null ? NotFound() : View(scan.Report);
    }

    [HttpGet("export/{id:guid}.json")]
    public async Task<IActionResult> ExportJson(Guid id, CancellationToken token)
    {
        var report = (await repo.GetAsync(id, token))?.Report;
        if (report is null) return NotFound();
        var json = JsonSerializer.Serialize(report,
            new JsonSerializerOptions(JsonSerializerDefaults.Web)
            { WriteIndented = true, Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) } });
        return File(Encoding.UTF8.GetBytes(json), "application/json", $"sitecheck-{id:N}.json");
    }

    [HttpGet("export/{id:guid}.html")]
    public async Task<IActionResult> ExportHtml(Guid id, CancellationToken token)
    {
        var report = (await repo.GetAsync(id, token))?.Report;
        if (report is null) return NotFound();
        var html = HtmlReportWriter.Render(report);
        return File(Encoding.UTF8.GetBytes(html), "text/html", $"sitecheck-{id:N}.html");
    }
}
