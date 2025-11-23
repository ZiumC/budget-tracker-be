using BudgetTracker.DbContexts;
using BudgetTracker.Tests.FunctionalTests.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;

namespace BudgetTracker.Tests.DbContexts
{
    public class InMemoryContext
    {
        private readonly IConfiguration _config;
        public InMemoryContext()
        {
            if (_config == null)
            {
                var inMemoryStringSettings = new Dictionary<string, string>
                {
                    {"Application:IsDev", "true"},
                };

                _config = new ConfigurationBuilder()
                    .AddInMemoryCollection(inMemoryStringSettings!)
                    .Build();
            }
        }
        public async Task<MainDbContext> GetMainDatabaseContextAsync()
        {
            var options = new DbContextOptionsBuilder<MainDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options;


            var fakeUser = new FakeCurrentUserService();

            var mainDb = new MainDbContext(options, fakeUser, _config);
            await mainDb.Database.EnsureCreatedAsync();
            return mainDb;
        }

        public async Task<AuthorizationDbContext> GetAuthDatabaseContextAsync()
        {
            var options = new DbContextOptionsBuilder<AuthorizationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .ConfigureWarnings(x => x.Ignore(InMemoryEventId.TransactionIgnoredWarning))
                .Options;

            var tokenDb = new AuthorizationDbContext(options, _config);
            await tokenDb.Database.EnsureCreatedAsync();
            return tokenDb;
        }
    }
}
