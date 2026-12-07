namespace Nexus.Core.Services.Models;

public record ExternalLoginResult(Guid Id, string Scheme, string CallbackPath);