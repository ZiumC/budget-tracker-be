using BudgetTracker.Models.Dtos.User;

namespace BudgetTracker.Services.AuthServices.Interfaces
{
    public interface ITokenAuthService
    {
        public string CreateRefreshToken();
        public string CreateAccessToken(UserDto user);
        public string ValidateTokens();
    }
}
