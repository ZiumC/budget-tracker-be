using System.ComponentModel.DataAnnotations;

namespace BudgetTracker.Models.Dtos.User
{
    public class UserBaseDto
    {
        [Required(ErrorMessage = "Field is required.")]
        [MinLength(3, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(150, ErrorMessage = "Maximum length is {1}.")]
        [RegularExpression("^[\\w\\-\\.]+@([\\w-]+\\.)+[\\w-]{2,}$", ErrorMessage = "Provided email is invalid")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Field is required.")]
        [MinLength(3, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(150, ErrorMessage = "Maximum length is {1}.")]
        [RegularExpression("^[\\w\\-\\.]+@([\\w-]+\\.)+[\\w-]{2,}$|[\\w\\-\\.]+", ErrorMessage = "Provided login is invalid")]
        public required string Login { get; set; }
    }

    public class RegisterUserDto : UserBaseDto
    {
        [Required(ErrorMessage = "Field is required.")]
        [MinLength(3, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(20, ErrorMessage = "Maximum length is {1}.")]
        [RegularExpression("((?=.*\\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[\\W]).{6,20})", ErrorMessage = "Provided password doesn't meet requirements")]
        public required string Password { get; set; }
    }

    public class GetUserDto : UserBaseDto
    {
        public required Guid Id { get; set; }
        public DateTime SuspendedDate { get; set; }
        public bool IsEmailConfirmed { get; set; }
    }
}
