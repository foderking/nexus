using System.Net;

namespace Nexus.Core.Settings;

public class ProxySettings
{
    public const string NAME = "Proxy";
    public required List<string> TrustedIPs { get; set; } = [];
    public required List<string> TrustedNetworks { get; set; } = [];
}