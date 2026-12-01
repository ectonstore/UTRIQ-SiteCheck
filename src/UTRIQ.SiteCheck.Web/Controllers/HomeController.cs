using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using UTRIQ.SiteCheck.Core.Contracts;

namespace UTRIQ.SiteCheck.Web.Controllers;

public sealed class HomeController(IScanRepository repository) : Controller
{
    public async Task<IActionResult> Index(CancellationToken token) =>
        View(await repository.RecentAsync(12, token));

    public IActionResult Language(string lang, string? returnUrl)
    {
        if (lang is not ("ar-SA" or "en-US")) return BadRequest();
        Response.Cookies.Append(CookieRequestCultureProvider.DefaultCookieName,
            CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(lang)),
            new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1),
                IsEssential = true, HttpOnly = true, SameSite = SameSiteMode.Lax, Secure = Request.IsHttps });
        return LocalRedirect(Url.IsLocalUrl(returnUrl) ? returnUrl! : "/");
    }

    public IActionResult Error() => View();
}
