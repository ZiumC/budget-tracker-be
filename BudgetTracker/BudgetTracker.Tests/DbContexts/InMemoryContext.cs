using BudgetTracker.DbContexts;
using BudgetTracker.Tests.Utils.Seed;
using BudgetTracker.Tests.Utils.Seed.DatabaseModelSeed;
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
            await db.Database.EnsureDeletedAsync();

            if (await db.Payment.CountAsync() <= 0)
            {
                new PaymentSeed()
                    .Payments.ForEach(p => db.Payment.Add(p));
                await db.SaveChangesAsync();
            }

            if (await db.PlannedPayment.CountAsync() <= 0)
            {
                new PlannedPaymentSeed()
                    .PlannedPayments.ForEach(pp => db.PlannedPayment.Add(pp));
                await db.SaveChangesAsync();
            }

            if (await db.Income.CountAsync() <= 0)
            {
                new IncomeSeed()
                    .Incomes.ForEach(i => db.Income.Add(i));
                await db.SaveChangesAsync();
            }

            if (await db.Budget.CountAsync() <= 0)
            {
                new BudgetSeed().
                    Budgets.ForEach(b => db.Budget.Add(b));
                await db.SaveChangesAsync();
            }

            return db;
        }
    }
}
