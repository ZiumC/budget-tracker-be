using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BudgetTracker.Infrastructure.EmailTemplates
{
    public class ExpiredTemporaryPasswordModel : PageModel
    {
        public required string Login { get; set; }
        public required string Password { get; set; }
        public required string Expiriation { get; set; }
        public void OnGet()
        {
        }
    }
}
