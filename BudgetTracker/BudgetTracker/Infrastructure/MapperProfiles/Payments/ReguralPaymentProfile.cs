using AutoMapper;
using BudgetTracker.Models.DatabaseModels.Payment;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Infrastructure.MapperProfiles.Payments
{
    public class ReguralPaymentProfile : Profile
    {
        public ReguralPaymentProfile()
        {
            CreateMap<PaymentModel, GetReguralPaymentDto>();
            CreateMap<PaymentModel[], GetReguralPaymentDto[]>();

            CreateMap<PostReguralPaymentDto, PaymentModel>();

            CreateMap<PutReguralPaymentDto, PaymentModel>();

            CreateMap<PostReguralPaymentDto, string?>()
                .ConstructUsing(src => src.AssignmentComment);
            CreateMap<PostReguralPaymentDto, Guid>()
                .ConstructUsing(src => src.IdPaymentCategory);
            CreateMap<PutReguralPaymentDto, string?>()
                .ConstructUsing(src => src.AssignmentComment);
            CreateMap<PutReguralPaymentDto, Guid>()
                .ConstructUsing(src => src.IdPaymentCategory);
        }
    }
}
