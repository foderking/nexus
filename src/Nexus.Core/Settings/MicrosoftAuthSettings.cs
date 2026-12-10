namespace Nexus.Core.Settings;

public class MicrosoftAuthSettings
{
    public const string NAME = "MicrosoftAuth";
    public required string ClientId { get; set; }
    public required string ClientSecret { get; set; }
    public required string Authority { get; set; }
}