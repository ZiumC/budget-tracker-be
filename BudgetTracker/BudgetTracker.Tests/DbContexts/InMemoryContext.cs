using BudgetTracker.DbContexts;
using BudgetTracker.Tests.FunctionalTests.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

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


            var fakeUser = new FakeCurrentUserService();

            var mainDb = new MainDbContext(options, fakeUser);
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
