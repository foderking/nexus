using System.ComponentModel.DataAnnotations;

namespace Nexus.Core.Settings;

public class GoogleAuthSettings
{
    public const string NAME = "GoogleAuth";
    public required string ClientId { get; set; }
    [MinLength(32)]
    public required string ClientSecret { get; set; }
    public required string Authority { get; set; }
}