namespace BudgetTracker.Models.Dtos.Auth
{
    public class JwtDto
    {
        public required string AccessToken { get; set; }
        public required string RefreshToken { get; set; }
        public required int Expires { get; set; }
    }
}
