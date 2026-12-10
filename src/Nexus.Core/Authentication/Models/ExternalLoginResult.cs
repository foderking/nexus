namespace Nexus.Core.Authentication.Models;

public record ExternalLoginResult(Guid Id, string Scheme, string ReturnPath);