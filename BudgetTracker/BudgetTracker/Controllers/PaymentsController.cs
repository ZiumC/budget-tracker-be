using Microsoft.AspNetCore.Mvc;
using System.Net;
using BudgetTracker.Infrastructure.Handlers;

namespace BudgetTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly ILogger<PaymentsController> _logger;
        private readonly ResponseErrorHandler<PaymentsController> _errorHandler;
        public PaymentsController(ILogger<PaymentsController> logger)
        {
            _logger = logger;
            _errorHandler = new ResponseErrorHandler<PaymentsController>(logger);
        }

        [HttpGet]
        public async Task<IActionResult> GetPayments()
        {
            //this is only for example ofc...
            bool succeess = false;
            if (!succeess)
            {
                var errorModel = _errorHandler.HandleError(
                    HttpContext,
                    HttpStatusCode.UnprocessableEntity);

                return UnprocessableEntity(errorModel);
            }
            return Ok();
        }
    }
}
