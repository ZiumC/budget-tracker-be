using BudgetTracker.DbContexts;
using BudgetTracker.Tests.Utils.Seed;
using BudgetTracker.Tests.Utils.Seed.DatabaseModelSeed;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BudgetTracker.Tests.FunctionalTests.Abstractions.GetFunctional
{
    public class FunctionalGetTestWebAppFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);

            builder.ConfigureTestServices(async services =>
            {
                services.RemoveAll(typeof(DbContextOptions<MainDbContext>));
                services.AddDbContext<MainDbContext>(options =>
                {
                    options.UseInMemoryDatabase(databaseName: "GetFunctionalTests");
                });

                var sp = services.BuildServiceProvider();
                using (var scope = sp.CreateScope())
                {
                    var scopedServices = scope.ServiceProvider;
                    var db = scopedServices.GetRequiredService<MainDbContext>();

                    await db.Database.EnsureDeletedAsync();

                    try
                    {
                        new BudgetSeed()
                            .Budgets.ForEach(b => db.Budget.Add(b));
                        await db.SaveChangesAsync();

                        new PaymentSeed()
                            .Payments.ForEach(p => db.Payment.Add(p));
                        await db.SaveChangesAsync();

                        new PlannedPaymentSeed()
                            .PlannedPayments.ForEach(pp => db.PlannedPayment.Add(pp));
                        await db.SaveChangesAsync();

                        new IncomeSeed()
                            .Incomes.ForEach(i => db.Income.Add(i));
                        await db.SaveChangesAsync();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.ToString());
                    }
                }
            });
        }
    }
}
