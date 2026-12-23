using System.Security.Claims;
using Moq;
using Nexus.Core.Authentication.Abstractions;
using Nexus.Core.Authentication.Models;
using Nexus.Core.Models;
using Nexus.Database.Entities.Identity;
using Nexus.Database.Enums;

namespace Nexus.Core.Tests.Authentication;

public static class ServiceMocks
{
    public static IClaimExtractor ClaimExtractorReturnsNone() {
        var claimExtractor = new Mock<IClaimExtractor>();
        claimExtractor
            .Setup(r => r.Extract(It.IsAny<ClaimsPrincipal>()))
            .Returns(None.Instance);
        return claimExtractor.Object;
    }

    public static IClaimExtractor ClaimExtractorReturnsSome() {
        var claimExtractor = new Mock<IClaimExtractor>();
        claimExtractor
            .Setup(r => r.Extract(It.IsAny<ClaimsPrincipal>()))
            .Returns(new Some<ClaimsResult>(new ClaimsResult("","","")));
        return claimExtractor.Object;
    }

    public static IIdentityProviderValidator ProviderValidatorReturnTrue() {
        var providerValidator = new Mock<IIdentityProviderValidator>();
        providerValidator
            .Setup(r => r.Validate(
                    It.IsAny<IdentityProviderType>(),
                    It.IsAny<ClaimsPrincipal>(),
                    It.IsAny<TenantProviderConfiguration>()
                )
            )
            .Returns(true);
        return providerValidator.Object;
    }
    public static IIdentityProviderValidator ProviderValidatorReturnFalse() {
        var providerValidator = new Mock<IIdentityProviderValidator>();
        providerValidator
            .Setup(r => r.Validate(
                    It.IsAny<IdentityProviderType>(),
                    It.IsAny<ClaimsPrincipal>(),
                    It.IsAny<TenantProviderConfiguration>()
                )
            )
            .Returns(false);
        return providerValidator.Object;
    }
    
}