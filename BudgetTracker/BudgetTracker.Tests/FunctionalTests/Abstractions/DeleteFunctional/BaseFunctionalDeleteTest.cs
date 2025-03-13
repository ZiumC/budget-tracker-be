namespace BudgetTracker.Tests.FunctionalTests.Abstractions.DeleteFunctional
{
    public class BaseFunctionalDeleteTest : IClassFixture<FunctionalDeleteTestWebAppFactory>
    {
        public HttpClient HttpClient { get; init; }

        public BaseFunctionalDeleteTest(FunctionalDeleteTestWebAppFactory factory)
        {
            HttpClient = factory.CreateClient();
        }
    }
}
