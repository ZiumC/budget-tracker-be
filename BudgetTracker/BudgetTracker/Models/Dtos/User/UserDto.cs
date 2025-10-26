namespace BudgetTracker.Models.Dtos.User
{
    public class UserDto
    {
        public required Guid Id { get; set; }
        public required string Email { get; set; }
        public required string Login { get; set; }
        public DateTime SuspendedDate { get; set; }
        public bool IsEmailConfirmed { get; set; }
    }
}
