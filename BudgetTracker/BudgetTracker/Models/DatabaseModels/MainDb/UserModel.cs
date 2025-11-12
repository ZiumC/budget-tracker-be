namespace BudgetTracker.Models.DatabaseModels.MainDb
{
    public class UserModel
    {
        public Guid Id { get; set; }
        public required string Email { get; set; }
        public required string Login { get; set; }
        public required string Password { get; set; }
        public required string PasswordSalt { get; set; }
        public required int LoginAttempts { get; set; }
        public required int ChangeAttempts { get; set; }
        public required bool IsEmailConfirmed { get; set; }
        public required bool IsEnabled2Fa { get; set; }
        public string? RefreshToken { get; set; }
        public string? TotpSecret { get; set; }
        public DateTime? SuspendedDate { get; set; }
        public DateTime? ChangeSuspendedDate { get; set; }
    }
}
