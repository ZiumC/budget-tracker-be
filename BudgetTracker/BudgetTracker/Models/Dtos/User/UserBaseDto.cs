using System.ComponentModel.DataAnnotations;

namespace BudgetTracker.Models.Dtos.User
{
    public class UserBaseDto
    {
        [Required(ErrorMessage = "Field is required.")]
        [MinLength(3, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(150, ErrorMessage = "Maximum length is {1}.")]
        [RegularExpression("^([\\w\\-\\.]+)@((\\[[0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}\\.)|(([\\w-]+\\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\\]?)$", ErrorMessage = "Provided email is invalid")]
        public required string Email { get; set; }

        [Required(ErrorMessage = "Field is required.")]
        [MinLength(3, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(150, ErrorMessage = "Maximum length is {1}.")]
        [RegularExpression("^([a-zA-Z0-9]{1,})$", ErrorMessage = "Provided login is invalid")]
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

    public class GetUserProfileDto : UserBaseDto
    {
        public required bool is2FaEnabled { get; set; }
        public required bool IsEmailConfirmed { get; set; }
        public required bool hasEmailToConfirm { get; set; }

    }
}
