using BudgetTracker.DbContexts;
using BudgetTracker.Tests.Utils.Seed;
using BudgetTracker.Tests.Utils.Seed.DatabaseModelSeed;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BudgetTracker.Tests.FunctionalTests.Abstractions.DeleteFunctional
{
    public class FunctionalDeleteTestWebAppFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);

            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll(typeof(DbContextOptions<MainDbContext>));
                services.AddDbContext<MainDbContext>(options =>
                {
                    options.UseInMemoryDatabase(databaseName: "DeleteFunctionalTests");
                });

                var sp = services.BuildServiceProvider();

                using (var scope = sp.CreateScope())
                {
                    var scopedServices = scope.ServiceProvider;
                    var db = scopedServices.GetRequiredService<MainDbContext>();

                    db.Database.EnsureDeleted();

                    try
                    {
                        new BudgetSeed()
                            .Budgets.ForEach(b => db.Budget.Add(b));
                        db.SaveChanges();

                        new PaymentSeed()
                            .Payments.ForEach(p => db.Payment.Add(p));
                        db.SaveChanges();

                        new PlannedPaymentSeed()
                            .PlannedPayments.ForEach(pp => db.PlannedPayment.Add(pp));
                        db.SaveChanges();

                        new IncomeSeed()
                            .Incomes.ForEach(i => db.Income.Add(i));
                        db.SaveChanges();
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
