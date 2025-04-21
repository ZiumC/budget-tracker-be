namespace BudgetTracker.Infrastructure.Status
{
    public class ServiceStatus<T>
    {
        public Status Status { get; set; }
        public string? Message { get; set; }
        public T? Value { get; set; }
    }
}
