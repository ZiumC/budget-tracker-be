using AutoMapper;
using BudgetTracker.Models.DatabaseModels.MainDb.Payment;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Infrastructure.MapperProfiles.Payments
{
    public class PaymentAssignmentProfile : Profile
    {
        public PaymentAssignmentProfile()
        {
            CreateMap<PaymentCategoryAssignmentModel, GetPaymentAssignmentDto>();
        }
    }
}
