using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BudgetTracker.Infrastructure.EmailTemplates
{
    public class ResetPasswordModel : PageModel
    {
        public required string Login { get; set; }
        public required string Password { get; set; }
        public required string? Link { get; set; }
        public required string Expiriation { get; set; }
        public required bool OtpWasPresent { get; set; }
        public void OnGet()
        {
        }
    }
}
