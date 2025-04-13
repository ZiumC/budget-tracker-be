using AutoMapper;
using BudgetTracker.Models.DatabaseModels.Payment;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Services.DatabaseServices;

namespace BudgetTracker.Services.BusinessServices
{
    public class PaymentBusinessService : IPaymentBusinessService
    {
        private readonly IMapper _mapper;
        private readonly IPaymentDbService _paymentDbService;
        private readonly ICategoryDbService _categoryDbService;

        public PaymentBusinessService(
            IMapper mapper,
            IPaymentDbService paymentDbService,
            ICategoryDbService categoryDbService)
        {
            _mapper = mapper;
            _paymentDbService = paymentDbService;
            _categoryDbService = categoryDbService;
        }

        public async Task<GetReguralPaymentDto?> GetPaymentAsync(Guid guid)
        {
            var paymentEntity = await _paymentDbService
                .GetPaymentEntityAsync(guid);

            return _mapper.Map<GetReguralPaymentDto?>(paymentEntity);
        }

        public async Task<bool?> UpdatePaymentAsync(
            Guid guid,
            PutReguralPaymentDto paymentDto)
        {
            var paymentEntity = await _paymentDbService
                .GetPaymentEntityAsync(guid);

            Guid idPaymentCategory = _mapper.Map<Guid>(paymentDto);
            var categoryEntity = await _categoryDbService
                .GetPaymentCategoryEntityAsync(idPaymentCategory);

            if (paymentEntity == null || categoryEntity == null)
            {
                return null;
            }

            var categoryAssignment = await _categoryDbService
                .GetPaymentCategoryAssignmentEntityAsync(
                    paymentEntity.IdCategoryAssignment);

            Payment mappedPayment = _mapper.Map<Payment>(paymentDto);
            paymentEntity.Name = mappedPayment.Name;
            paymentEntity.Price = mappedPayment.Price;
            paymentEntity.Refund = mappedPayment.Refund;
            paymentEntity.Comment = mappedPayment.Comment;
            paymentEntity.IsPaid = mappedPayment.IsPaid;
            paymentEntity.DateUpdated = DateTime.Now;

            string? assignmentComment = _mapper.Map<string?>(paymentDto);

            if (idPaymentCategory != categoryAssignment!.IdPaymentCategory ||
                !assignmentComment!.Equals(categoryAssignment?.Comment))
            {
                return await _paymentDbService
                    .UpdatPaymentBaseEntityDataWithAssignmentAsync(
                        paymentEntity,
                        idPaymentCategory,
                        assignmentComment);
            }
            else
            {
                return await _paymentDbService.UpdatPaymentBaseEntityDataAsync(
                    paymentEntity);
            }
        }

        public async Task<bool?> DeletePaymentBaseAsync(
            Guid guid,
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

            return await _paymentDbService
                .DeletePaymentBaseEntity(paymentBaseEntity);
        }

        public async Task<bool?> PatchPaymentBaseStatusAsync(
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

        public async Task<bool?> UpdatePlannedPaymentAsync(
            Guid guid,
            PutPlannedPaymentDto plannedPaymentDto)
        {
            var plannedPaymentEntity = await _paymentDbService
                .GetPlannedPaymentEntityAsync(guid);

            Guid idPaymentCategory = _mapper.Map<Guid>(plannedPaymentDto);
            var categoryEntity = await _categoryDbService
                .GetPaymentCategoryEntityAsync(idPaymentCategory);

            if (plannedPaymentEntity == null || categoryEntity == null)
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

            string? comment = _mapper.Map<string?>(plannedPaymentDto);

            return await _paymentDbService
                .UpdatPaymentBaseEntityDataWithAssignmentAsync(
                    plannedPaymentEntity,
                    idPaymentCategory,
                    comment);
        }
    }
}
