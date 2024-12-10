using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Infrastructure.Requests.Routes;
using BudgetTracker.Infrastructure.Requests.Utils;
using BudgetTracker.Models.ErrorModels;
using Swashbuckle.AspNetCore.Annotations;
using BudgetTracker.Services.DatabaseServices.PaymentService;

namespace BudgetTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IPaymentDbService _paymentDbService;
        private readonly ErrorModelCreator _errorResponse;

        public PaymentsController(
            IPaymentDbService paymentDbService,
            IMapper mapper,
            IConfiguration config)
        {
            _mapper = mapper;
            _config = config;
            _errorResponse = new ErrorModelCreator();
            _paymentDbService = paymentDbService;
        }

        /// <summary>
        /// Returns payment by guid
        /// </summary>
        /// <param name="guid">Budget unique identifier.</param>
        /// <returns>A payment object.</returns>
        [SwaggerResponse(200, "Ok", typeof(PaymentDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [SwaggerResponse(422, "Unprocessable Entity", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutes.GuidPath)]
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
