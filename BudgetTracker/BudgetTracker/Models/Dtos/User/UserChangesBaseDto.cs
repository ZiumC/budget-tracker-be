using System.ComponentModel.DataAnnotations;

namespace BudgetTracker.Models.Dtos.User
{
    public class UserChangesBaseDto
    {
        [Required(ErrorMessage = "Field is required.")]
        [MinLength(3, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(20, ErrorMessage = "Maximum length is {1}.")]
        [RegularExpression("((?=.*\\d)(?=.*[a-z])(?=.*[A-Z])(?=.*[\\W]).{6,20})", ErrorMessage = "Provided password doesn't meet requirements")]
        public required string Password { get; set; }
    }

    public class ChangeUserPasswordDto : UserChangesBaseDto
    {
        [Required(ErrorMessage = "Field is required.")]
        [MinLength(3, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(20, ErrorMessage = "Maximum length is {1}.")]
        [RegularExpression("^(?=.*[A-Z].*[A-Z])(?=.*[a-z].*[a-z].*[a-z])(?=.*[!@#$&*])(?=.*[0-9].*[0-9]).{3,20}$", ErrorMessage = "Provided password doesn't meet requirements")]

        public required string NewPassword { get; set; }
    }

    public class ChangeUserEmailDto : UserChangesBaseDto
    {
        [Required(ErrorMessage = "Field is required.")]
        [MinLength(3, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(150, ErrorMessage = "Maximum length is {1}.")]
        [RegularExpression("^([\\w\\-\\.]+)@((\\[[0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}\\.)|(([\\w-]+\\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\\]?)$", ErrorMessage = "Provided email is invalid")]
        public required string Email { get; set; }
    }
}
