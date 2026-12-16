using System.ComponentModel.DataAnnotations;

namespace Nexus.Core.Settings;

public class GoogleAuthSettings
{
    public const string NAME = "GoogleAuth";
    [Required]
    public required string ClientId { get; set; }
    [Required]
    [MinLength(32)]
    public required string ClientSecret { get; set; }
    [Required]
    public required string Authority { get; set; }
}