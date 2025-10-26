namespace BudgetTracker.Models.Dtos.User
{
    public class RegisterDto
    {
        public required string Email { get; set; }
        public required string Login { get; set; }
        public required string Password { get; set; }
    }
}
