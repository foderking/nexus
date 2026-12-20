using Microsoft.Extensions.Time.Testing;
using Moq;
using Nexus.Core.Authentication;
using Nexus.Database;

namespace Nexus.Core.Tests.Authentication;

[Collection(PostgresCollection.Name)]
public class LoginInitiationTests(PostgresDatabaseFixture _fixture)
{
    private readonly ExternalLoginService _loginService = new(
        _fixture.GetDbContext, new FakeTimeProvider(DateTimeOffset.Now),
        new IdentityProviderValidator([]), 
        new ClaimExtractor(new FakeTimeProvider(DateTimeOffset.Now))
    );

    [Fact]
    public void Test1() {   
        Assert.True(true);
    }
}