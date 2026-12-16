using System.ComponentModel.DataAnnotations;

namespace Nexus.Core.Settings;

public class CookieSettings
{
    public const string NAME = "Cookies";
    [Range(1, 24)]
    [Required]
    public int ExpiryInHours { get; set; }
    [Range(1, 365)]
    [Required]
    public int MaximumExpiryInDays { get; set; }
}