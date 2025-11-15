using System.ComponentModel.DataAnnotations;

namespace BudgetTracker.Models.Dtos.Auth
{
    public class PasswordBase
    {
        [Required(ErrorMessage = "Field is required.")]
        [MinLength(3, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(150, ErrorMessage = "Maximum length is {1}.")]
        [RegularExpression("^([\\w\\-\\.]+)@((\\[[0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}\\.)|(([\\w-]+\\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\\]?)$", ErrorMessage = "Provided email is invalid")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Field is required.")]
        [MinLength(3, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(150, ErrorMessage = "Maximum length is {1}.")]
        [RegularExpression("^([\\w\\-\\.]+)@((\\[[0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}\\.)|(([\\w-]+\\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\\]?)|([a-zA-Z0-9]{1,})$", ErrorMessage = "Provided login is invalid")]
        public required string Login { get; set; }
    }
    public class ResetPasswordDto : PasswordBase
    {
    }

    public class NewPasswordDto : PasswordBase
    {
        [Required(ErrorMessage = "Field is required.")]
        [MinLength(3, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(20, ErrorMessage = "Maximum length is {1}.")]
        [RegularExpression("^(?=.*[A-Z].*[A-Z])(?=.*[a-z].*[a-z].*[a-z])(?=.*[!@#$&*])(?=.*[0-9].*[0-9]).{3,20}$", ErrorMessage = "Provided password doesn't meet requirements")]

        public required string NewPassword { get; set; }

        [Required(ErrorMessage = "Field is required.")]
        [MinLength(3, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(15, ErrorMessage = "Maximum length is {1}.")]
        public required string ChallangePassword { get; set; }
    }
}
