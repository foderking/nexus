using System.ComponentModel.DataAnnotations;

namespace Nexus.Core.Settings;

public class MicrosoftAuthSettings
{
    public const string NAME = "MicrosoftAuth";
    public required string ClientId { get; set; }
    [MinLength(32)]
    public required string ClientSecret { get; set; }
    public required string Authority { get; set; }
}