using Microsoft.AspNetCore.Mvc;
using BudgetTracker.Infrastructure.Handlers;
using BudgetTracker.Services.DatabaseServices;
using AutoMapper;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly ILogger<PaymentsController> _logger;
        private readonly IMapper _mapper;
        private readonly ResponseErrorHandler<PaymentsController> _errorHandler;
        private readonly IPaymentDbService _paymentDbService;

        public PaymentsController(
            ILogger<PaymentsController> logger,
            IPaymentDbService paymentDbService,
            IMapper mapper)
        {
            _logger = logger;
            _mapper = mapper;
            _errorHandler = new ResponseErrorHandler<PaymentsController>(logger);
            _paymentDbService = paymentDbService;
        }

        [HttpGet("{guid}")]
        public async Task<IActionResult> GetPayment(string guid)
        {
            Guid parsedGuid;
            Guid.TryParse(guid, out parsedGuid);

            using (var getPayments = _paymentDbService.GetPaymentAsync(parsedGuid))
            {
                var paymentsEntity = await getPayments;
                if (paymentsEntity == null)
                {
                    return NotFound();
                }

                return Ok(_mapper.Map<PaymentDto>(paymentsEntity));
            }
        }
    }
}
