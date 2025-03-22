using BudgetTracker.DbContexts;
using Microsoft.EntityFrameworkCore;

namespace BudgetTracker.Tests.DbContexts
{
    public class InMemoryContext
    {
        public async Task<MainDbContext> GetDatabaseContextAsync()
        {
            var options = new DbContextOptionsBuilder<MainDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            var db = new MainDbContext(options);
            await db.Database.EnsureCreatedAsync();
            return db;
        }
    }
}
