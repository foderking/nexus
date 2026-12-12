using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;

namespace Nexus.Core.Authentication.Models;

public record LoginOrchestrationModel(
    AuthenticationProperties? Properties,
    ClaimsPrincipal? Principal,
    string Scheme
);