using Microsoft.Extensions.Time.Testing;
using Nexus.Core.Authentication;
using Nexus.Core.Authentication.Models;
using Nexus.Core.Models;
using Nexus.Database.Enums;

namespace Nexus.Core.Tests.Authentication;

[Collection(PostgresCollection.Name)]
public class LoginInitiationTests(TenantSeedFixture tenantSeed): IClassFixture<TenantSeedFixture>
{
    private readonly ExternalLoginService _loginService = new(
        tenantSeed.DbContext, new FakeTimeProvider(DateTimeOffset.UtcNow),
        new IdentityProviderValidator([]), 
        new ClaimExtractor(new FakeTimeProvider(DateTimeOffset.Now))
    );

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
        Assert.True(res is Failure<GenericError>);
    }
    
    [Fact]
    public async Task UnregisteredProviderReturnsError() {
        var res = await _loginService.InitiateLoginAsync(
            new ExternalLoginModel(
                tenantSeed.RootTenant,
                IdentityProviderType.Custom,
                "/",
                null
            )
            , CancellationToken.None);
        Assert.True(res is Failure<GenericError>);
    }
    
    [Fact]
    public async Task InvalidReturnPathIsReplaced() {
        var res = await _loginService.InitiateLoginAsync(
            new ExternalLoginModel(
                tenantSeed.RootTenant,
                IdentityProviderType.Google,
                "https://evil.com",
                null
            )
            , CancellationToken.None);
        Assert.True(res is Success<ExternalLoginResult> ({ ReturnPath: "/" }));
        
        res = await _loginService.InitiateLoginAsync(
            new ExternalLoginModel(
                tenantSeed.RootTenant,
                IdentityProviderType.Google,
                "https%3A%2F%2Fevil.com",
                null
            )
            , CancellationToken.None);
        Assert.True(res is Success<ExternalLoginResult> ({ ReturnPath: "/" }));
        
        res = await _loginService.InitiateLoginAsync(
            new ExternalLoginModel(
                tenantSeed.RootTenant,
                IdentityProviderType.Google,
                "//evil.com",
                null
            )
            , CancellationToken.None);
        Assert.True(res is Success<ExternalLoginResult> ({ ReturnPath: "/" }));
        
        res = await _loginService.InitiateLoginAsync(
            new ExternalLoginModel(
                tenantSeed.RootTenant,
                IdentityProviderType.Google,
                "https://example.com@evil.com/path",
                null
            )
            , CancellationToken.None);
        Assert.True(res is Success<ExternalLoginResult> ({ ReturnPath: "/" }));
        
        res = await _loginService.InitiateLoginAsync(
            new ExternalLoginModel(
                tenantSeed.RootTenant,
                IdentityProviderType.Google,
                "/dashboard",
                null
            ) , CancellationToken.None);
        Assert.True(res is Success<ExternalLoginResult> ({ ReturnPath: "/dashboard" }));
    }

    [Fact]
    public async Task InactiveTenantReturnError() {
        var res = await _loginService.InitiateLoginAsync(
            new ExternalLoginModel(
                tenantSeed.InactiveTenant,
                IdentityProviderType.Microsoft,
                "/",
                null
            )
            , CancellationToken.None);
        Assert.True(res is Failure<GenericError>);
    }

    [Fact]
    public async Task InactiveTenantIdentityProviderReturnError() {
        var res = await _loginService.InitiateLoginAsync(
            new ExternalLoginModel(
                tenantSeed.ActiveTenant,
                tenantSeed.ActiveTenantDisabledProvider,
                "/",
                null
            )
            , CancellationToken.None);
        Assert.True(res is Failure<GenericError>);
    }
}