using System.ComponentModel.DataAnnotations;

namespace Nexus.Core.Settings;

public class ProxySettings
{
    public const string NAME = "Proxy";
    [MinLength(32)]
    public required List<string> TrustedIPs { get; set; } = [];
    [MinLength(32)]
    public required List<string> TrustedNetworks { get; set; } = [];
}