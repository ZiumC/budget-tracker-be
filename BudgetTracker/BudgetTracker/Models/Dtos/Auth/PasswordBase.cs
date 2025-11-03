using System.ComponentModel.DataAnnotations;

namespace BudgetTracker.Models.Dtos.Auth
{
    public class PasswordBase
    {
        [Required(ErrorMessage = "Field is required.")]
        [RegularExpression("^[\\w\\-\\.]+@([\\w-]+\\.)+[\\w-]{2,}$|[\\w\\-\\.]+")]
        [MinLength(3, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(150, ErrorMessage = "Maximum length is {1}.")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Field is required.")]
        [MinLength(3, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(150, ErrorMessage = "Maximum length is {1}.")]
        [RegularExpression("^[\\w\\-\\.]+@([\\w-]+\\.)+[\\w-]{2,}$|[\\w\\-\\.]+")]
        public required string Login { get; set; }
    }
    public class ResetPasswordDto : PasswordBase
    {
    }

    public class SetPasswordDto : PasswordBase
    {
        [Required(ErrorMessage = "Field is required.")]
        [MinLength(3, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(20, ErrorMessage = "Maximum length is {1}.")]
        [RegularExpression("((?=.*\\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[\\W]).{6,20})", ErrorMessage = "Provided password doesn't meet requirements")]

        public required string NewPassword { get; set; }

        [Required(ErrorMessage = "Field is required.")]
        [MinLength(3, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(15, ErrorMessage = "Maximum length is {1}.")]
        public required string ChallangePassword { get; set; }
    }
}
