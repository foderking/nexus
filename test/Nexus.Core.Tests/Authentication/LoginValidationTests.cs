using System.Security.Claims;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Time.Testing;
using Nexus.Core.Authentication;
using Nexus.Core.Authentication.Models;
using Nexus.Database;
using Nexus.Database.Entities.Identity;
using Nexus.Database.Enums;

namespace Nexus.Core.Tests.Authentication;

[Collection(PostgresCollection.Name)]
public class LoginValidationTests: IClassFixture<TenantSeedFixture>, IDisposable, IAsyncDisposable
{
    private readonly DateTimeOffset _timeNow = DateTimeOffset.UtcNow;
    private readonly NexusDbContext _dbContext;
    private readonly TenantSeedFixture _tenantSeed;
    
    public LoginValidationTests(TenantSeedFixture tenantSeed) {
        _tenantSeed = tenantSeed;
        _dbContext = tenantSeed.DbContext;
    }

    [Fact]
    public async Task SuccessAttemptPasses() {
        
        var loginService = new ExternalLoginService(
            _dbContext, 
            new FakeTimeProvider(_timeNow),
            ServiceMocks.ProviderValidatorReturnTrue(),
            ServiceMocks.ClaimExtractorReturnsSome()
        );
        
        var res = await loginService.InitiateLoginAsync(
            new ExternalLoginModel(
                _tenantSeed.RootTenant,
                _tenantSeed.RootTenantProvider,
                "/dashboard",
                null
            )
            , CancellationToken.None);
        
        var result = Assert.IsSuccess(res);
        
        var validationResult = await loginService.ValidateLoginAsync(
            result.Id, "", new ClaimsPrincipal(), _tenantSeed.RootTenantAuthScheme, CancellationToken.None
        );
        
        Assert.IsSome(validationResult);

        var tmp = await _dbContext.ReadOnly<AuthenticationAttempt>()
            .Where(x => x.Id == result.Id)
            .Select(x => new { x.Status })
            .FirstOrDefaultAsync();

        if (tmp is null)
            throw new ArgumentNullException();

        Assert.Equal(AuthenticationStatus.Completed, tmp.Status);
    }
    
    [Fact]
    public async Task SecondAttemptFails() {
        var loginService = new ExternalLoginService(
            _dbContext, 
            new FakeTimeProvider(_timeNow),
            ServiceMocks.ProviderValidatorReturnTrue(),
            ServiceMocks.ClaimExtractorReturnsSome()
        );
        
        var res = await loginService.InitiateLoginAsync(
            new ExternalLoginModel(
                _tenantSeed.RootTenant,
                _tenantSeed.RootTenantProvider,
                "/dashboard",
                null
            )
            , CancellationToken.None);
        
        var result = Assert.IsSuccess(res);
        
        var validationResult = await loginService.ValidateLoginAsync(
            result.Id, "", new ClaimsPrincipal(), _tenantSeed.RootTenantAuthScheme, CancellationToken.None
        );
        
        Assert.IsSome(validationResult);

        validationResult = await loginService.ValidateLoginAsync(
            result.Id, "", new ClaimsPrincipal(), _tenantSeed.RootTenantAuthScheme, CancellationToken.None
        );
        
        Assert.IsNone(validationResult);
    }

    [Fact]
    public async Task AttemptFailsOnConfigValidationFailure() {
        var loginService = new ExternalLoginService(
            _dbContext,
            new FakeTimeProvider(_timeNow),
            ServiceMocks.ProviderValidatorReturnFalse(),
            ServiceMocks.ClaimExtractorReturnsSome()
        );
        var res = await loginService.InitiateLoginAsync(
            new ExternalLoginModel(
                _tenantSeed.RootTenant,
                _tenantSeed.RootTenantProvider,
                "/dashboard",
                null
            )
            , CancellationToken.None);
        
        var result = Assert.IsSuccess(res);

        var validationResult = await loginService.ValidateLoginAsync(
            result.Id, "", new ClaimsPrincipal(), _tenantSeed.RootTenantAuthScheme, CancellationToken.None
        );

        Assert.IsNone(validationResult);
    }
    
    [Fact]
    public async Task AttemptFailsOnClaimExtractionFailure() {
        var loginService = new ExternalLoginService(
            _dbContext,
            new FakeTimeProvider(_timeNow),
            ServiceMocks.ProviderValidatorReturnTrue(),
            ServiceMocks.ClaimExtractorReturnsNone()
        );
        var res = await loginService.InitiateLoginAsync(
            new ExternalLoginModel(
                _tenantSeed.RootTenant,
                _tenantSeed.RootTenantProvider,
                "/dashboard",
                null
            )
            , CancellationToken.None);
        
        var result = Assert.IsSuccess(res);

        var validationResult = await loginService.ValidateLoginAsync(
            result.Id, "", new ClaimsPrincipal(), _tenantSeed.RootTenantAuthScheme, CancellationToken.None
        );

        Assert.IsNone(validationResult);
    }

    [Fact]
    public async Task ExpiredAttemptFails() {
        var timeProvider = new FakeTimeProvider(_timeNow);
        
        var loginService = new ExternalLoginService(
            _dbContext, 
            timeProvider,
            ServiceMocks.ProviderValidatorReturnTrue(),
            ServiceMocks.ClaimExtractorReturnsSome()
        );
        
        var res = await loginService.InitiateLoginAsync(
            new ExternalLoginModel(
                _tenantSeed.RootTenant,
                _tenantSeed.RootTenantProvider,
                "/dashboard",
                null
            )
            , CancellationToken.None);
        
        var result = Assert.IsSuccess(res);

        timeProvider.Advance(TimeSpan.FromMinutes(AuthenticationAttempt.EXPIRY_IN_MINUTES));
        
        var validationResult = await loginService.ValidateLoginAsync(
            result.Id, "", new ClaimsPrincipal(), _tenantSeed.RootTenantAuthScheme, CancellationToken.None
        );

        Assert.IsNone(validationResult);

        var attempt = await _dbContext.ReadOnly<AuthenticationAttempt>()
            .Where(x => x.Id == result.Id)
            .FirstOrDefaultAsync();

        if (attempt is null)
            throw new ArgumentNullException();

        Assert.Equal(AuthenticationStatus.Expired, attempt.Status);
    }
    
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(9)]
    [InlineData(10)]
    public async Task ConcurrentValidationOnlyOneSucceeds(int _) {
        const int callers = 20;
        var timeProvider = new FakeTimeProvider(_timeNow);

        ExternalLoginService NewService(NexusDbContext ctx) => 
            new(
                ctx, timeProvider,
                ServiceMocks.ProviderValidatorReturnTrue(),
                ServiceMocks.ClaimExtractorReturnsSome()
            );

        // arrange: create the attempt with its own context
        await using var setupCtx = _tenantSeed.DbContext;
        var res = await NewService(setupCtx).InitiateLoginAsync(
            new ExternalLoginModel(
                _tenantSeed.RootTenant, 
                _tenantSeed.RootTenantProvider, 
                "/", null
            ), CancellationToken.None
        );
        Guid attemptId = Assert.IsSuccess(res).Id;

        // one context per caller, connections opened up front
        var contexts = Enumerable.Range(0, callers).Select(_ => _tenantSeed.DbContext).ToList();
        try {
            foreach (var ctx in contexts)
                await ctx.Database.OpenConnectionAsync();

            var gate = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);

            var tasks = contexts.Select(ctx => Task.Run(async () => {
                await gate.Task;
                return await NewService(ctx).ValidateLoginAsync(
                    attemptId, "issuer", new ClaimsPrincipal(),
                    _tenantSeed.RootTenantAuthScheme, CancellationToken.None);
            })).ToList();

            gate.SetResult();   // release everyone together
            var results = await Task.WhenAll(tasks);

            Assert.Single(results, r => !r.IsNone);
            Assert.Equal(callers - 1, results.Count(r => r.IsNone));
        }
        finally {
            foreach (var ctx in contexts)
                await ctx.DisposeAsync();
        }

        // assert against the database with a fresh context
        await using var assertCtx = _tenantSeed.DbContext;
        var status = await assertCtx.ReadOnly<AuthenticationAttempt>()
            .Where(x => x.Id == attemptId)
            .Select(x => x.Status)
            .SingleAsync();
        Assert.Equal(AuthenticationStatus.Completed, status);
    }

    public void Dispose() {
        _dbContext.Dispose();
    }

    public async ValueTask DisposeAsync() {
        await _dbContext.DisposeAsync();
    }
}