using System.ComponentModel.DataAnnotations;

namespace BudgetTracker.Models.Dtos.Auth
{
    public class LoginBase
    {
        [Required(ErrorMessage = "Field is required.")]
        [RegularExpression("^([\\w\\-\\.]+)@((\\[[0-9]{1,3}\\.[0-9]{1,3}\\.[0-9]{1,3}\\.)|(([\\w-]+\\.)+))([a-zA-Z]{2,4}|[0-9]{1,3})(\\]?)|([a-zA-Z0-9]{1,})$", ErrorMessage = "Login or Email is invalid")]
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
