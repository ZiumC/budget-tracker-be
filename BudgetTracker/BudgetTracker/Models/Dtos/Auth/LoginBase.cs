using System.ComponentModel.DataAnnotations;

namespace BudgetTracker.Models.Dtos.Auth
{
    public class LoginBase
    {
        [Required(ErrorMessage = "Field is required.")]
        [RegularExpression("(^[\\w\\-\\.]+@([\\w-]+\\.)+[\\w-]{2,}$)|(^[a-zA-Z0-9]+$)", ErrorMessage = "Login or Email is invalid")]
        [MinLength(3, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(150, ErrorMessage = "Maximum length is {1}.")]
        public required string EmailOrLogin { get; set; }
    }

    public class LoginDto : LoginBase
    {
        [Required(ErrorMessage = "Field is required.")]
        [MinLength(3, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(20, ErrorMessage = "Maximum length is {1}.")]
        public required string Password { get; set; }
    }

    public class VerifyDto : LoginBase
    {
        [Required(ErrorMessage = "Field is required.")]
        [MinLength(6, ErrorMessage = "Minimum length is {1}.")]
        [MaxLength(6, ErrorMessage = "Maximum length is {1}.")]
        public required string Code { get; set; }
    }
}
