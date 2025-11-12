using BudgetTracker.Configurations;
using BudgetTracker.Models.DatabaseModels.MainDb;
using BudgetTracker.Repositories;
using BudgetTracker.Tests.DbContexts;
using FluentAssertions;

namespace BudgetTracker.Tests.UnitTests.Repositories.AppRepositories
{
    public class UserRepositoryTests
    {
        [Fact]
        public async Task GetUserByEmailOrLogin_ReturnsUserData()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var userRepository = new UserRepository(dbContext);
            string login = DbSeed.User.User1.Login;
            string email = DbSeed.User.User1.Email;

            //Act
            var searchByLoginResult = await userRepository
                .GetUserByEmailOrLogin(login);
            var searchByEmailResult = await userRepository
                .GetUserByEmailOrLogin(email);

            //Assert
            searchByLoginResult.Should().NotBeNull();
            searchByLoginResult!.Login.Should().Be(login);
            searchByEmailResult.Should().NotBeNull();
            searchByEmailResult!.Email.Should().Be(email);
        }

        [Fact]
        public async Task GetUserByEmailOrLogin_ReturnsNull()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var userRepository = new UserRepository(dbContext);
            string loginLowerCase = DbSeed.User.User1.Login.ToLower();
            string loginUpperCase = DbSeed.User.User1.Login.ToUpper();
            string emailUpperCase = DbSeed.User.User1.Email.ToUpper();

            //Act
            var searchByLoginResultLowerCase = await userRepository
                .GetUserByEmailOrLogin(loginLowerCase);
            var searchByEmailResultUpperCase = await userRepository
                .GetUserByEmailOrLogin(emailUpperCase);
            var searchByLoginResultUpperCase = await userRepository
                .GetUserByEmailOrLogin(loginUpperCase);

            //Assert
            searchByLoginResultLowerCase.Should().BeNull();
            searchByEmailResultUpperCase.Should().BeNull();
            searchByLoginResultUpperCase.Should().BeNull();
        }

        [Fact]
        public async Task UpdateUserDataAsync_ShouldUpdateData()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var userRepository = new UserRepository(dbContext);
            var userDataToUpdate = await userRepository
                .GetUserByEmailOrLogin(DbSeed.User.User2.Login);
            string newEmail = "t@t.t";

            //Act
            userDataToUpdate!.Email = newEmail;
            var updateResult = await userRepository
                .UpdateUserDataAsync(userDataToUpdate);
            var userDataAfterUpdate = await userRepository
                .GetUserByEmailOrLogin(newEmail);

            //Assert
            updateResult.Should().BeTrue();
            userDataAfterUpdate.Should().NotBeNull();
            userDataAfterUpdate!.Email.Should().Be(newEmail);
        }

        [Fact]
        public async Task CreateUserAsync_ShouldReturnTrue()
        {
            //Arrange
            var dbContext = await new InMemoryContext()
                .GetMainDatabaseContextAsync();
            var userRepository = new UserRepository(dbContext);
            var userModel = new UserModel
            {
                Email = "ttr@tt.tt",
                Login = "ttr",
                Password = "supersecurepass",
                PasswordSalt = "PasswordSalt",
                LoginAttempts = 0,
                ChangeAttempts = 0,
                IsEmailConfirmed = false,
                IsEnabled2Fa = false,
            };

            //Act
            var result = await userRepository
                .CreateUserAsync(userModel);

            //Assert
            result.Should().BeTrue();
        }
    }
}
