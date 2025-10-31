using BudgetTracker.Models.DatabaseModels.AuthorizationDb;
using BudgetTracker.Repositories;
using BudgetTracker.Tests.DbContexts;
using FluentAssertions;

namespace BudgetTracker.Tests.UnitTests.Repositories.AuthRepositories
{
    public class TokenRepositoryTests
    {
        [Fact]
        public async Task SaveTokenAsync_SavesToken()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetTokenDatabaseContextAsync();
            var tokenRepository = new AuthorizationRepository(dbContext);
            var tokenToSave = new BlackListTokenModel
            {
                Type = "Bearer",
                AccessToken = "eyMoCkEdAcCeSsToKeN111=",
                DateCreated = DateTime.Now
            };

            //Act
            var saveResult = await tokenRepository
                .SaveTokenAsync(tokenToSave);
            var savedToken = await tokenRepository
                .GetBlackListedTokenAsync(tokenToSave.AccessToken);

            //Assert
            saveResult.Should().BeTrue();
            savedToken.Should().NotBeNull();
            savedToken!.AccessToken.Should().Be(tokenToSave.AccessToken);
        }
    }
}
