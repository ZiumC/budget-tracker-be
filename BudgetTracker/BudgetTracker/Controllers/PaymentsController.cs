using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BudgetTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetPayments()
        {
            throw new Exception("aaaa error");

            //return Ok();
        }
    }
}
