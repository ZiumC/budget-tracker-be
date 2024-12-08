using BudgetTracker.DbContexts;
using BudgetTracker.Tests.DbContexts;
using BudgetTracker.Tests.Utils;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace BudgetTracker.Tests.FunctionalTests.Abstractions
{
    public class FunctionalTestWebAppFactory : WebApplicationFactory<Program>
    {

        private readonly MainDbContext _inMemoryDbContext = new InMemoryContext().GetDatabaseContextAsync(true).Result;

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            base.ConfigureWebHost(builder);

            builder.ConfigureTestServices(services =>
            {
                services.RemoveAll(typeof(DbContextOptions<MainDbContext>));
                services.AddDbContext<MainDbContext>(options =>
                {
                    options.UseInMemoryDatabase(Dictionaries.DatabaseGuid.ToString());
                });
            });
        }
    }
}
