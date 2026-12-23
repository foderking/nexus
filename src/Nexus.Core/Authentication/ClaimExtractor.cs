using System.Security.Claims;
using Nexus.Core.Authentication.Abstractions;
using Nexus.Core.Authentication.Models;
using Nexus.Core.Models;

namespace Nexus.Core.Authentication;

public class ClaimExtractor(TimeProvider timeProvider): IClaimExtractor
{
    public NexusOption<ClaimsResult> Extract(ClaimsPrincipal principal) {
        
        var subject = principal.FindFirst("sub")?.Value;

        if (subject is null)
            return None.Instance;
        
        var email = principal.FindFirst("email")?.Value
                    ?? principal.FindFirst("preferred_username")?.Value;
        
        var name = principal.FindFirst("name")?.Value
                   ?? email
                   ?? principal.FindFirst("preferred_username")?.Value
                   ?? $"User{timeProvider.GetUtcNow().ToUnixTimeSeconds()}";

        return new ClaimsResult(
            Subject: subject,
            Email: email,
            Name: name
        );
    }
}