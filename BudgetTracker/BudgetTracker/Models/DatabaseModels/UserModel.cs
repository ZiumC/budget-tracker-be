using BudgetTracker.Models.DatabaseModel;

namespace BudgetTracker.Models.DatabaseModels
{
    public class UserModel
    {
        public Guid Id { get; set; }
        public required string Email { get; set; }
        public required string Login { get; set; }
        public required string Password { get; set; }
        public required string PasswordSalt { get; set; }
        public required int LoginAttempts { get; set; }
        public string? RefreshToken { get; set; }
        public DateTime? SuspendedDate { get; set; }
        public bool IsEmailConfirmed { get; set; }

        public virtual ICollection<BudgetModel>? Budgets { get; set; }
    }
}
