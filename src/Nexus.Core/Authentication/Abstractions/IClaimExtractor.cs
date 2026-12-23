using System.Security.Claims;
using Nexus.Core.Authentication.Models;
using Nexus.Core.Models;

namespace Nexus.Core.Authentication.Abstractions;

public interface IClaimExtractor
{
    public NexusOption<ClaimsResult> Extract(ClaimsPrincipal principal);
}