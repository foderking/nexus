using System.ComponentModel.DataAnnotations;

namespace Nexus.Core.Settings;

public class ProxySettings
{
    public const string NAME = "Proxy";
    [Required]
    public required List<string> TrustedIPs { get; set; } = [];
    [Required]
    public required List<string> TrustedNetworks { get; set; } = [];
}