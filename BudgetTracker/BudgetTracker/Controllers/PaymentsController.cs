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
        private readonly ResponseErrorHandler<PaymentsController> _errorHandler;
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
            _errorHandler = new ResponseErrorHandler<PaymentsController>(logger);
            _paymentDbService = paymentDbService;
        }

        [HttpGet("{guid}")]
        public async Task<IActionResult> GetPayment(string guid)
        {
            Guid parsedGuid;
            bool isGuidCorrect = Guid.TryParse(guid, out parsedGuid);

            if (!isGuidCorrect)
            {
                return UnprocessableEntity(_errorHandler.HandleError(
                    HttpContext,
                    HttpStatusCode.UnprocessableEntity,
                    _config["Application:ErrorMessages:Guid"]));
            }

            var paymentEntity = await _paymentDbService.GetPaymentAsync(parsedGuid);
            if (paymentEntity == null)
            {
                return NotFound(_errorHandler.HandleError(
                HttpContext,
                HttpStatusCode.NotFound));
            }

            return Ok(_mapper.Map<PaymentDto>(paymentEntity));
        }
    }
}
