using Microsoft.AspNetCore.Mvc;
using BudgetTracker.Infrastructure.Handlers;
using BudgetTracker.Services.DatabaseServices;
using AutoMapper;
using BudgetTracker.Models.Dtos;
using System.Net;

namespace BudgetTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly ErrorResponse _errorResponse;
        private readonly IConfiguration _config;
        private readonly IPaymentDbService _paymentDbService;

        public PaymentsController(
            ILogger<PaymentsController> logger,
            IPaymentDbService paymentDbService,
            IMapper mapper,
            IConfiguration config)
        {
            _mapper = mapper;
            _config = config;
            _errorResponse = new ErrorResponse();
            _paymentDbService = paymentDbService;
        }

        [HttpGet("{guid}")]
        public async Task<IActionResult> GetPayment(Guid guid)
        {
            var paymentEntity = await _paymentDbService.GetPaymentAsync(guid);
            if (paymentEntity == null)
            {
                return NotFound(_errorResponse.Create404ErrorModel(HttpContext.Request.Path));
            }

            return Ok(_mapper.Map<PaymentDto>(paymentEntity));
        }
    }
}
