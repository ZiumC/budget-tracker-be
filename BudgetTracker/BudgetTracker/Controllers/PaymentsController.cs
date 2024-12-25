using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Infrastructure.Requests.Routes;
using BudgetTracker.Infrastructure.Requests.Utils;
using BudgetTracker.Models.ErrorModels;
using Swashbuckle.AspNetCore.Annotations;
using BudgetTracker.Services.DatabaseServices;
using BudgetTracker.Services.BusinessServices;

namespace BudgetTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PaymentsController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IConfiguration _config;
        private readonly IPaymentDbService _paymentDbService;
        private readonly IPaymentBusinessService _paymentBusinessService;
        private readonly ErrorModelUtils _errorResponse;

        public PaymentsController(
            IMapper mapper,
            IConfiguration config,
            IPaymentBusinessService paymentBusinessService,
            IPaymentDbService paymentDbService)
        {
            _mapper = mapper;
            _config = config;
            _paymentBusinessService = paymentBusinessService;
            _paymentDbService = paymentDbService;
            _errorResponse = new ErrorModelUtils();
        }

        /// <summary>
        /// Returns payment by guid
        /// </summary>
        /// <param name="guid">Budget unique identifier.</param>
        /// <returns>A payment object.</returns>
        [SwaggerResponse(200, "Ok", typeof(GetPaymentDto))]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [HttpGet(ApiRoutes.GuidPath)]
        public async Task<IActionResult> GetPayment(Guid guid)
        {
            var paymentEntity = await _paymentDbService.GetPaymentEntityAsync(guid);
            if (paymentEntity == null)
            {
                return NotFound(_errorResponse.Create404ErrorModel(HttpContext.Request.Path));
            }

            return Ok(_mapper.Map<GetPaymentDto>(paymentEntity));
        }

        /// <summary>
        /// Updates payment by guid
        /// </summary>
        /// <param name="guid">Payment unique identifier.</param>
        /// <param name="paymentDto">Payment data.</param>
        [SwaggerResponse(204, "No Content")]
        [SwaggerResponse(400, "Bad Bequest", typeof(ResponseErrorModel))]
        [SwaggerResponse(404, "Not found", typeof(ResponseErrorModel))]
        [SwaggerResponse(422, "Unprocessable Entity", typeof(ResponseErrorModel))]
        [HttpPut(ApiRoutes.GuidPath)]
        public async Task<IActionResult> UpdatePayment(Guid guid, PutPaymentDto paymentDto)
        {
            bool? isUpdated = await _paymentBusinessService
                .UpdatePaymentAsync(guid, paymentDto);

            if (isUpdated == null)
            {
                return NotFound(_errorResponse
                    .Create404ErrorModel(HttpContext.Request.Path));
            }

            if (isUpdated.HasValue && !isUpdated.Value)
            {
                return UnprocessableEntity(
                    _errorResponse.Create422ErrorModel(
                        HttpContext.Request.Path,
                        _config["Application:ErrorMessages:Model"])
                    );
            }

            return NoContent();
        }
    }
}
