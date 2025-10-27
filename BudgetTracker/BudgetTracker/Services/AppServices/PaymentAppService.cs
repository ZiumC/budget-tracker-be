using AutoMapper;
using BudgetTracker.Infrastructure.Status;
using BudgetTracker.Models.DatabaseModels.MainDb.Payment;
using BudgetTracker.Models.Dtos;
using BudgetTracker.Repositories.Interfaces;
using BudgetTracker.Services.AppServices.Interfaces;

namespace BudgetTracker.Services.AppServices
{
    public class PaymentAppService : IPaymentAppService
    {
        private readonly IMapper _mapper;
        private readonly IPaymentRepository _paymentRepository;
        private readonly ICategoryRepository _categoryRepository;

        public PaymentAppService(
            IMapper mapper,
            IPaymentRepository paymentRepository,
            ICategoryRepository categoryRepository)
        {
            _mapper = mapper;
            _paymentRepository = paymentRepository;
            _categoryRepository = categoryRepository;
        }

        public async Task<ServiceStatus<GetReguralPaymentDto>> GetPaymentAsync(Guid guid)
        {
            var paymentEntity = await _paymentRepository
                .GetPaymentEntityAsync(guid);

            if (paymentEntity == null)
            {
                return new ServiceStatus<GetReguralPaymentDto>
                {
                    Status = Status.NOT_FOUND,
                    Result = null
                };
            }

            return new ServiceStatus<GetReguralPaymentDto>
            {
                Status = Status.SUCCESS,
                Result = _mapper.Map<GetReguralPaymentDto?>(paymentEntity)
            };
        }

        public async Task<ServiceStatus<bool>> UpdatePaymentAsync(
            Guid guid,
            PutReguralPaymentDto paymentDto)
        {
            var paymentEntity = await _paymentRepository
                .GetPaymentEntityAsync(guid);

            if (paymentEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                    Result = false
                };
            }

            Guid idPaymentCategory = _mapper.Map<Guid>(paymentDto);
            var categoryEntity = await _categoryRepository
                .GetCategoryBaseEntityAsync(idPaymentCategory);

            if (categoryEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                    Result = false
                };
            }

            var assignmentEntity = await _categoryRepository
                .GetPaymentAssignmentEntityAsync(paymentEntity.Id);

            string? assignmentComment = _mapper.Map<string?>(paymentDto);

            if (assignmentEntity != null)
            {
                assignmentEntity.Comment = assignmentComment;
                assignmentEntity.DateUpdated = DateTime.UtcNow;
                assignmentEntity.IdPayment = paymentEntity.Id;
                assignmentEntity.IdCategory = categoryEntity.Id;
            }
            else
            {
                var isSuccessfullyCreated = await _paymentRepository
                    .CreatePaymentAssignmentAsync(
                        new PaymentCategoryAssignmentModel
                        {
                            Comment = assignmentComment,
                            DateUpdated = DateTime.UtcNow,
                            IdPayment = paymentEntity.Id,
                            IdCategory = categoryEntity.Id
                        });

                if (!isSuccessfullyCreated)
                {
                    return new ServiceStatus<bool>
                    {
                        Status = Status.ENTITY_FAILURE,
                        Result = false,
                        Message = "Repository error, not updated"
                    };
                }
            }

            RegularPaymentModel mappedPaymentDto = _mapper.Map<RegularPaymentModel>(paymentDto);
            paymentEntity.Name = mappedPaymentDto.Name;
            paymentEntity.Price = mappedPaymentDto.Price;
            paymentEntity.Refund = mappedPaymentDto.Refund;
            paymentEntity.Comment = mappedPaymentDto.Comment;
            paymentEntity.IsPaid = mappedPaymentDto.IsPaid;
            paymentEntity.DateUpdated = DateTime.Now;

            var isSuccessfullyUpdated = await _paymentRepository
                .UpdatPaymentBaseEntityAsync(
                    paymentEntity,
                    assignmentEntity);

            if (!isSuccessfullyUpdated)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.ENTITY_FAILURE,
                    Result = false,
                    Message = "Repository error, not updated"
                };
            }

            return new ServiceStatus<bool>
            {
                Status = Status.SUCCESS,
                Result = true
            };
        }

        public async Task<ServiceStatus<bool>> DeletePaymentBaseWithAssignmentAsync(
            Guid guid,
            bool isPlanned)
        {
            PaymentBase? paymentBaseEntity = null;
            if (isPlanned)
            {
                paymentBaseEntity = await _paymentRepository
                    .GetPlannedPaymentEntityAsync(guid);
            }
            else
            {
                paymentBaseEntity = await _paymentRepository
                    .GetPaymentEntityAsync(guid);
            }

            if (paymentBaseEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                    Result = false
                };
            }

            var paymentAssignmentEntity = await _categoryRepository
                .GetPaymentAssignmentEntityAsync(guid);

            var isSuccessfullyDeleted = await _paymentRepository
                .DeletePaymentBaseAsync(
                    paymentBaseEntity,
                    paymentAssignmentEntity);

            if (!isSuccessfullyDeleted)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.FAILURE,
                    Result = false
                };
            }

            return new ServiceStatus<bool>
            {
                Status = Status.SUCCESS,
                Result = true
            };
        }

        public async Task<ServiceStatus<bool>> PatchPaymentBaseStatusAsync(
            Guid guid,
            PaymentStatusDto paymentDto,
            bool isPlanned)
        {
            PaymentBase? paymentBaseEntity = null;
            if (isPlanned)
            {
                paymentBaseEntity = await _paymentRepository
                    .GetPlannedPaymentEntityAsync(guid);
            }
            else
            {
                paymentBaseEntity = await _paymentRepository
                    .GetPaymentEntityAsync(guid);
            }

            if (paymentBaseEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                    Result = false
                };
            }

            bool isPaidDto = _mapper.Map<PaymentStatusDto>(paymentDto).IsPaid;
            if (isPlanned && isPaidDto)
            {
                var plannedPAymentEntity = (PlannedPaymentModel)paymentBaseEntity;
                if (plannedPAymentEntity.RealPrice <= 0)
                {
                    return new ServiceStatus<bool>
                    {
                        Status = Status.VALIDATION_FAILURE,
                        Message = "Paid status can't be true when real price is 0.00 PLN",
                        Result = false
                    };
                }
            }

            paymentBaseEntity.IsPaid = isPaidDto;
            paymentBaseEntity.DateUpdated = DateTime.Now;

            var isSuccessfullyUpdated = await _paymentRepository
                .UpdatPaymentStatusEntityAsync(
                    paymentBaseEntity);

            if (!isSuccessfullyUpdated)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.FAILURE,
                    Result = false,
                    Message = "Repository error, not updated"
                };
            }

            return new ServiceStatus<bool>
            {
                Status = Status.SUCCESS,
                Result = true
            };
        }

        public async Task<ServiceStatus<bool>> UpdatePlannedPaymentAsync(
            Guid guid,
            PutPlannedPaymentDto plannedPaymentDto)
        {
            PlannedPaymentModel mappedPlannedPayment = _mapper.Map<PlannedPaymentModel>(plannedPaymentDto);

            if (mappedPlannedPayment.IsPaid && mappedPlannedPayment.RealPrice <= 0)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.VALIDATION_FAILURE,
                    Message = "Paid status can't be true when real price is 0.00 PLN",
                    Result = false
                };
            }

            var plannedPaymentEntity = await _paymentRepository
                .GetPlannedPaymentEntityAsync(guid);

            if (plannedPaymentEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                    Result = false
                };
            }

            Guid idPaymentCategory = _mapper.Map<Guid>(plannedPaymentDto);
            var categoryEntity = await _categoryRepository
                .GetCategoryBaseEntityAsync(idPaymentCategory);

            if (categoryEntity == null)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.NOT_FOUND,
                    Result = false
                };
            }

            var categoryAssignmentEntity = await _categoryRepository
                .GetPaymentAssignmentEntityAsync(
                    plannedPaymentEntity.Id);

            string? assignmentComment = _mapper.Map<string?>(plannedPaymentDto);

            if (categoryAssignmentEntity != null)
            {
                categoryAssignmentEntity.Comment = _mapper.Map<string?>(plannedPaymentDto);
                categoryAssignmentEntity.DateUpdated = DateTime.UtcNow;
                categoryAssignmentEntity.IdCategory = categoryEntity.Id;
                categoryAssignmentEntity.IdPayment = plannedPaymentEntity.Id;
            }
            else
            {
                var isSuccessfullyCreated = await _paymentRepository
                    .CreatePaymentAssignmentAsync(
                        new PaymentCategoryAssignmentModel
                        {
                            Comment = assignmentComment,
                            DateUpdated = DateTime.UtcNow,
                            IdPayment = plannedPaymentEntity.Id,
                            IdCategory = categoryEntity.Id
                        });

                if (!isSuccessfullyCreated)
                {
                    return new ServiceStatus<bool>
                    {
                        Status = Status.ENTITY_FAILURE,
                        Result = false,
                        Message = "Repository error, not updated"
                    };
                }
            }

            plannedPaymentEntity.Name = mappedPlannedPayment.Name;
            plannedPaymentEntity.Estimated = mappedPlannedPayment.Estimated;
            plannedPaymentEntity.RealPrice = mappedPlannedPayment.RealPrice;
            plannedPaymentEntity.IsPaid = mappedPlannedPayment.IsPaid;
            plannedPaymentEntity.Comment = mappedPlannedPayment.Comment;
            plannedPaymentEntity.DateUpdated = DateTime.Now;

            var isSuccessfullyUpdated = await _paymentRepository
                .UpdatPaymentBaseEntityAsync(
                    plannedPaymentEntity,
                    categoryAssignmentEntity);

            if (!isSuccessfullyUpdated)
            {
                return new ServiceStatus<bool>
                {
                    Status = Status.ENTITY_FAILURE,
                    Result = false,
                    Message = "Repository error, not updated"
                };
            }

            return new ServiceStatus<bool>
            {
                Status = Status.SUCCESS,
                Result = true
            };
        }

        public async Task<ServiceStatus<GetPaymentAssignmentDto>> GetPaymentBaseAssignmentAsync(
            Guid guid,
            bool isPlanned)
        {
            PaymentBase? paymentEntity = null;
            if (isPlanned)
            {
                paymentEntity = await _paymentRepository
                    .GetPlannedPaymentEntityAsync(guid);
            }
            else
            {
                paymentEntity = await _paymentRepository
                    .GetPaymentEntityAsync(guid);
            }
            if (paymentEntity == null)
            {
                return new ServiceStatus<GetPaymentAssignmentDto>
                {
                    Status = Status.NOT_FOUND,
                    Result = null
                };
            }

            var paymentAssignmentEntity = await _paymentRepository
                .GetPaymentBaseAssignmentAsync(guid);
            if (paymentAssignmentEntity == null)
            {
                return new ServiceStatus<GetPaymentAssignmentDto>
                {
                    Status = Status.NOT_FOUND,
                    Result = null
                };
            }

            var categoryEntity = await _categoryRepository
                .GetCategoryBaseEntityAsync(paymentAssignmentEntity.IdCategory);
            if (categoryEntity == null)
            {
                return new ServiceStatus<GetPaymentAssignmentDto>
                {
                    Status = Status.NOT_FOUND,
                    Result = null
                };
            }

            var mappedAssignment = _mapper.Map<GetPaymentAssignmentDto>(paymentAssignmentEntity);
            mappedAssignment.Category = _mapper.Map<GetPaymentCategoryDto>(categoryEntity);

            return new ServiceStatus<GetPaymentAssignmentDto>
            {
                Status = Status.SUCCESS,
                Result = mappedAssignment
            };
        }
    }
}
