using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace BudgetTracker.Tests.FunctionalTests.Abstractions
{
    public class FunctionalWebApplicationFactory<TEntryPoint> : WebApplicationFactory<TEntryPoint> where TEntryPoint : class
    {
        protected override IHost CreateHost(IHostBuilder builder)
        {
            builder.ConfigureAppConfiguration((context, config) =>
            {
                config.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Application:Smtp:UseSmtp"] = "false",
                    ["Application:IsDev"] = "true",
                });
            });

            return base.CreateHost(builder);
        }
    }
}
