using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;
using Moq;
using Nexus.Core.Authentication;
using Nexus.Core.Authentication.Abstractions;
using Nexus.Core.Authentication.Models;
using Nexus.Core.Models;
using Nexus.Database;
using Nexus.Database.Entities.Identity;
using Nexus.Database.Enums;

namespace Nexus.Core.Tests.Authentication;

[Collection(PostgresCollection.Name)]
public class LoginInitiationTests : IClassFixture<TenantSeedFixture>, IDisposable, IAsyncDisposable
{
    private readonly DateTimeOffset _timeNow = DateTimeOffset.UtcNow;
    private readonly NexusDbContext _dbContext;
    private readonly ExternalLoginService _loginService;
    private readonly TenantSeedFixture _tenantSeed;
    
    public LoginInitiationTests(TenantSeedFixture tenantSeed) {
        _tenantSeed = tenantSeed;
        _dbContext = tenantSeed.DbContext;
        
        _loginService = new(
            _dbContext,
            new FakeTimeProvider(_timeNow),
            ServiceMocks.ProviderValidatorReturnTrue(),
            ServiceMocks.ClaimExtractorReturnsNone()
        );
    }

    [Fact]
    public async Task UnknownSlugReturnError() {
        var res = await _loginService.InitiateLoginAsync(
            new ExternalLoginModel(
                "asdfaskfasf",
                IdentityProviderType.Google,
                "/",
                null
            ), CancellationToken.None
        );
        Assert.IsFailure(res, ExternalLoginError.ValidTenantNotFound.Instance);
    }
    
    [Fact]
    public async Task UnregisteredProviderReturnsError() {
        var res = await _loginService.InitiateLoginAsync(
            new ExternalLoginModel(
                _tenantSeed.RootTenant,
                IdentityProviderType.Custom,
                "/",
                null
            )
            , CancellationToken.None);
        Assert.IsFailure(res, ExternalLoginError.ValidTenantNotFound.Instance);
    }

    [Fact]
    public async Task TenantWithoutProviderConfigReturnError() {
        var res = await _loginService.InitiateLoginAsync(
            new ExternalLoginModel(
                _tenantSeed.NoConfigTenant,
                _tenantSeed.NoConfigTenantProvider,
                "/",
                null
            )
            , CancellationToken.None);
        Assert.IsFailure(res, ExternalLoginError.ConfigurationInvalid .Instance);
    }

    [Theory]
    [InlineData("https://evil.com")]
    [InlineData("https%3A%2F%2Fevil.com")]
    [InlineData("//evil.com")]
    [InlineData(@"/\evil.com")]
    [InlineData(@"\\evil.com")]
    [InlineData(@"/\/evil.com")]
    [InlineData("/%2F%2Fevil.com")]
    [InlineData("https://example.com@evil.com/path")]
    [InlineData("%2e%2e%2fdashboard")]
    [InlineData("")]
    [InlineData("javascript:alert(1)")]
    [InlineData("~/x")]
    public async Task InvalidReturnPathIsReplaced(string returnPath) {
        var res = await _loginService.InitiateLoginAsync(
            new ExternalLoginModel(
                _tenantSeed.RootTenant,
                IdentityProviderType.Google,
                returnPath,
                null
            )
            , CancellationToken.None);
        var result = Assert.IsSuccess(res);
        Assert.Equal("/", result.ReturnPath);
    }

    [Fact]
    public async Task ValidReturnPathRemains() {
        var res = await _loginService.InitiateLoginAsync(
            new ExternalLoginModel(
                _tenantSeed.RootTenant,
                IdentityProviderType.Google,
                "/dashboard",
                null
            ) , CancellationToken.None);
        var result = Assert.IsSuccess(res);
        Assert.Equal("/dashboard", result.ReturnPath);
    }

    [Fact]
    public async Task InactiveTenantReturnError() {
        var res = await _loginService.InitiateLoginAsync(
            new ExternalLoginModel(
                _tenantSeed.InactiveTenant,
                _tenantSeed.InactiveTenantProvider,
                "/",
                null
            )
            , CancellationToken.None);
        Assert.IsFailure(res, ExternalLoginError.ValidTenantNotFound.Instance);
    }

    [Fact]
    public async Task InactiveTenantIdentityProviderReturnError() {
        var res = await _loginService.InitiateLoginAsync(
            new ExternalLoginModel(
                _tenantSeed.ActiveTenant,
                _tenantSeed.ActiveTenantDisabledProvider,
                "/",
                null
            )
            , CancellationToken.None);
        Assert.IsFailure(res, ExternalLoginError.ValidTenantNotFound.Instance);
    }

    [Fact]
    public async Task ValidTenantCreatesValidAttempt() {
        var res = await _loginService.InitiateLoginAsync(
            new ExternalLoginModel(
                _tenantSeed.RootTenant,
                _tenantSeed.RootTenantProvider,
                "/dashboard",
                null
            )
            , CancellationToken.None);
        var result = Assert.IsSuccess(res);
        var attempt = await _dbContext.Set<AuthenticationAttempt>()
            .Where(x => x.Id == result.Id).FirstOrDefaultAsync();
        if (attempt is null)
            throw new ArgumentNullException();
        var tenantIdentityProvider = await _dbContext.Set<TenantIdentityProvider>()
            .Where(x => x.Id == attempt.TenantIdentityProviderId)
            .Select(x => new {x.Configuration, x.IdentityProvider!.Scheme})
            .FirstOrDefaultAsync();
        if (tenantIdentityProvider is null)
            throw new ArgumentNullException();
        Assert.Equal(AuthenticationStatus.Pending, attempt.Status);
        Assert.Equal(_timeNow.AddMinutes(AuthenticationAttempt.EXPIRY_IN_MINUTES), attempt.ExpiresAt);
        Assert.Equal(tenantIdentityProvider.Configuration, attempt.ProviderConfiguration);
        Assert.Equal(tenantIdentityProvider.Scheme, attempt.Scheme);
    }

    public void Dispose() {
        _dbContext.Dispose();
    }

    public async ValueTask DisposeAsync() {
        await _dbContext.DisposeAsync();
    }
}