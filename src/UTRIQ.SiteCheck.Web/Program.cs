using System.Globalization;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Localization;
using Microsoft.EntityFrameworkCore;
using UTRIQ.SiteCheck.Analysis.Services;
using UTRIQ.SiteCheck.Core.Contracts;
using UTRIQ.SiteCheck.Infrastructure.Data;
using UTRIQ.SiteCheck.Infrastructure.Network;
using UTRIQ.SiteCheck.Web.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddLocalization();
var cultures = new[] { new CultureInfo("ar-SA"), new CultureInfo("en-US") };
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture("ar-SA");
    options.SupportedCultures = cultures;
    options.SupportedUICultures = cultures;
    options.RequestCultureProviders = [new CookieRequestCultureProvider()];
});

var dataDirectory = builder.Configuration["Storage:DataDirectory"];
if (string.IsNullOrWhiteSpace(dataDirectory))
    dataDirectory = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
Directory.CreateDirectory(dataDirectory);
var database = Path.Combine(dataDirectory, "sitecheck.db");
builder.Services.AddDbContextFactory<SiteCheckDbContext>(options =>
    options.UseSqlite($"Data Source={database}"));
builder.Services.AddSingleton<IScanRepository, SqliteScanRepository>();
builder.Services.AddSingleton<ISafeHttpFetcher, SafeHttpFetcher>();
builder.Services.AddSingleton<IHtmlAnalyzer, HtmlSeoAnalyzer>();
builder.Services.AddSingleton<ISeoScanner, SeoScanner>();
builder.Services.AddSingleton<ScanJobQueue>();
builder.Services.AddHostedService<ScanWorker>();
builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddPolicy("start-scan", context => RateLimitPartition.GetFixedWindowLimiter(
        partitionKey: context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        factory: _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = 6, Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0, AutoReplenishment = true
        }));
});

var app = builder.Build();
await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<IDbContextFactory<SiteCheckDbContext>>();
    await using var context = await db.CreateDbContextAsync();
    await context.Database.EnsureCreatedAsync();
}
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseRequestLocalization();
app.UseRateLimiter();
app.Use(async (context, next) =>
{
    context.Response.Headers["X-Content-Type-Options"] = "nosniff";
    context.Response.Headers["X-Frame-Options"] = "DENY";
    context.Response.Headers["Referrer-Policy"] = "no-referrer";
    context.Response.Headers["Content-Security-Policy"] =
        "default-src 'self'; img-src 'self' data:; style-src 'self'; script-src 'self'; object-src 'none'; base-uri 'self'; form-action 'self'; frame-ancestors 'none'";
    await next();
});
app.MapGet("/health", () => Results.Ok(new { status = "healthy" }));
app.MapControllerRoute("default", "{controller=Home}/{action=Index}/{id?}");
app.Run();

public partial class Program { }
