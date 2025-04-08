using AutoMapper;
using BudgetTracker.Models.DatabaseModel;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Services.DatabaseServices;

namespace BudgetTracker.Services.BusinessServices
{
    public class PaymentBusinessService : IPaymentBusinessService
    {
        private readonly IMapper _mapper;
        private readonly IPaymentDbService _paymentDbService;

        public PaymentBusinessService(
            IMapper mapper,
            IPaymentDbService paymentDbService)
        {
            _mapper = mapper;
            _paymentDbService = paymentDbService;
        }

        public async Task<GetPaymentDto?> GetPaymentAsync(Guid guid)
        {
            var paymentEntity = await _paymentDbService
                .GetPaymentEntityAsync(guid);

            return _mapper.Map<GetPaymentDto?>(paymentEntity);
        }

        public async Task<bool?> UpdatePaymentAsync(
            Guid guid,
            PutPaymentDto paymentDto)
        {
            var paymentEntity = await _paymentDbService
                .GetPaymentEntityAsync(guid);

            if (paymentEntity == null)
            {
                return null;
            }

            Payment mappedPayment = _mapper.Map<Payment>(paymentDto);
            paymentEntity.Name = mappedPayment.Name;
            paymentEntity.Price = mappedPayment.Price;
            paymentEntity.Refund = mappedPayment.Refund;
            paymentEntity.IsPaid = mappedPayment.IsPaid;
            paymentEntity.Comment = mappedPayment.Comment;
            paymentEntity.DateUpdated = DateTime.Now;

            return await _paymentDbService
                .UpdatPaymentBaseEntityDataAsync(paymentEntity);
        }

        public async Task<bool?> DeletePaymentAsync(Guid guid)
        {
            var paymentEntity = await _paymentDbService
                .GetPaymentEntityAsync(guid);

            if (paymentEntity == null)
            {
                return null;
            }

            return await _paymentDbService
                .DeletePaymentEntity(paymentEntity);
        }

        public async Task<bool?> PatchPaymentsStatusAsync(
            Guid guid,
            PaymentStatusDto paymentDto,
            bool isPlanned)
        {
            PaymentBase? paymentBaseEntity = null;
            if (isPlanned)
            {
                paymentBaseEntity = await _paymentDbService
                    .GetPlannedPaymentEntityAsync(guid);
            }
            else
            {
                paymentBaseEntity = await _paymentDbService
                    .GetPaymentEntityAsync(guid);
            }

            if (paymentBaseEntity == null)
            {
                return null;
            }

            paymentBaseEntity.IsPaid = _mapper.Map<PaymentStatusDto>(paymentDto).IsPaid;
            paymentBaseEntity.DateUpdated = DateTime.Now;

            return await _paymentDbService
                .UpdatPaymentBaseEntityDataAsync(paymentBaseEntity);
        }

        public async Task<bool?> DeletePlannedPaymentAsync(Guid guid)
        {
            var plannedPaymentEntity = await _paymentDbService
                .GetPlannedPaymentEntityAsync(guid);

            if (plannedPaymentEntity == null)
            {
                return null;
            }

            return await _paymentDbService
                .DeletePlannedPaymentEntity(plannedPaymentEntity);
        }

        public async Task<bool?> PatchPlannedPaymentAsync(
            Guid guid,
            PaymentStatusDto paymentDto)
        {
            var paymentEntity = await _paymentDbService
                .GetPlannedPaymentEntityAsync(guid);

            if (paymentEntity == null)
            {
                return null;
            }

            paymentEntity.IsPaid = _mapper.Map<PaymentStatusDto>(paymentDto).IsPaid;
            paymentEntity.DateUpdated = DateTime.Now;

            return await _paymentDbService
                .UpdatPlannedPaymentEntityDataAsync(paymentEntity);
        }

        public async Task<bool?> UpdatePlannedPaymentAsync(
            Guid guid,
            PutPlannedPaymentDto plannedPaymentDto)
        {
            var plannedPaymentEntity = await _paymentDbService
                .GetPlannedPaymentEntityAsync(guid);

            if (plannedPaymentEntity == null)
            {
                return null;
            }

            PlannedPayment mappedPlannedPayment = _mapper.Map<PlannedPayment>(plannedPaymentDto);
            plannedPaymentEntity.Name = mappedPlannedPayment.Name;
            plannedPaymentEntity.Estimated = mappedPlannedPayment.Estimated;
            plannedPaymentEntity.RealPrice = mappedPlannedPayment.RealPrice;
            plannedPaymentEntity.IsPaid = mappedPlannedPayment.IsPaid;
            plannedPaymentEntity.Comment = mappedPlannedPayment.Comment;
            plannedPaymentEntity.DateUpdated = DateTime.Now;

            return await _paymentDbService
                .UpdatPlannedPaymentEntityDataAsync(plannedPaymentEntity);
        }
    }
}
