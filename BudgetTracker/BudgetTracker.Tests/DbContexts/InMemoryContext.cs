using BudgetTracker.DbContexts;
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

            var mainDb = new MainDbContext(options);
            await mainDb.Database.EnsureCreatedAsync();
            return mainDb;
        }

        public async Task<TokenDbContext> GetTokenDatabaseContextAsync()
        {
            var options = new DbContextOptionsBuilder<TokenDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options;

            var tokenDb = new TokenDbContext(options);
            await tokenDb.Database.EnsureCreatedAsync();
            return tokenDb;
        }
    }
}
