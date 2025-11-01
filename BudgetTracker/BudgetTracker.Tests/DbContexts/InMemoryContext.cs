using BudgetTracker.Configurations;
using BudgetTracker.DbContexts;
using BudgetTracker.Services.AuthServices;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Security.Claims;

namespace BudgetTracker.Tests.DbContexts
{
    public class InMemoryContext
    {
        public async Task<MainDbContext> GetMainDatabaseContextAsync()
        {
            var options = new DbContextOptionsBuilder<MainDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options;

            var httpContextAccessor = new HttpContextAccessor();
            httpContextAccessor.HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, DbSeed.User.User1.Id.ToString())
                }, "fake auth"))
            };

            var currentUserService = new CurrentUserService(httpContextAccessor);

            var mainDb = new MainDbContext(options, currentUserService);
            await mainDb.Database.EnsureCreatedAsync();
            return mainDb;
        }

        public async Task<AuthorizationDbContext> GetAuthDatabaseContextAsync()
        {
            var options = new DbContextOptionsBuilder<AuthorizationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options;

            var tokenDb = new AuthorizationDbContext(options);
            await tokenDb.Database.EnsureCreatedAsync();
            return tokenDb;
        }
    }
}
