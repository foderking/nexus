using System.Net;
using Microsoft.AspNetCore.HttpOverrides;
using Nexus.Core.Settings;

namespace Nexus.Web.Configuration;

public static class ProxyConfiguration
{

    public static void ConfigureProxyServices(this IServiceCollection services, IConfiguration configuration) {
        var proxyConfig = configuration.GetSection(ProxySettings.NAME).Get<ProxySettings>()
                 ?? throw new InvalidOperationException("proxy configuration is missing.");
        // Configure the Forwarded Headers options
        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;

            // Trust a specific proxy IP eg 127.0.0.1
            foreach (var ipString in proxyConfig.TrustedIPs)
            {
                if (IPAddress.TryParse(ipString, out var ip))
                {
                    options.KnownProxies.Add(ip);
                }
                else throw new InvalidOperationException("proxy configuration is invalid.");
            }

            // trust an entire network subnet eg 10.0.0.0/8
            foreach (var networkString in proxyConfig.TrustedNetworks)
            {
                var parts = networkString.Split('/');
                if (parts.Length == 2 && 
                    IPAddress.TryParse(parts[0], out var ip) && 
                    int.TryParse(parts[1], out var mask)) {
                    options.KnownIPNetworks.Add(new System.Net.IPNetwork(ip, mask));
                }
                else throw new InvalidOperationException("proxy configuration is invalid.");
            }
        }); 
    }

    public static void ConfigureProxyApplication(this WebApplication app, IConfiguration configuration) {
        app.UseForwardedHeaders();
    }
}