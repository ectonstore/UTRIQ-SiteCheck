using System.ComponentModel.DataAnnotations;

namespace UTRIQ.SiteCheck.Web.Models;

public sealed class ScanInputModel
{
    [Required, StringLength(2048, MinimumLength = 8)]
    public string Url { get; set; } = "";
}
