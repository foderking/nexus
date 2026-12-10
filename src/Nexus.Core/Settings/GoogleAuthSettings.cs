namespace Nexus.Core.Settings;

public class GoogleAuthSettings
{
    public const string NAME = "GoogleAuth";
    public required string ClientId { get; set; }
    public required string ClientSecret { get; set; }
    public required string Authority { get; set; }
}