namespace BudgetTracker.Models.Dtos.Auth
{
    public class OtpAuthDto
    {
        public required string Issuer { get; set; }
        public required string Secret { get; set; }
        public required string OtpUri { get; set; }
        public required string QrCode { get; set; }
    }
}
