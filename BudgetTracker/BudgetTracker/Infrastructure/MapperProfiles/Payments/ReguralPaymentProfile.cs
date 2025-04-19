using AutoMapper;
using BudgetTracker.Models.DatabaseModels.Payment;
using BudgetTracker.Models.Dtos;

namespace BudgetTracker.Infrastructure.MapperProfiles.Payments
{
    public class ReguralPaymentProfile : Profile
    {
        public ReguralPaymentProfile()
        {
            CreateMap<Payment, GetReguralPaymentDto>();
            CreateMap<Payment[], GetReguralPaymentDto[]>();

            CreateMap<PostReguralPaymentDto, Payment>();

            CreateMap<PutReguralPaymentDto, Payment>();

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
