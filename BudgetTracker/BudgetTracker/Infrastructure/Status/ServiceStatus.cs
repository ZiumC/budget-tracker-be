namespace BudgetTracker.Infrastructure.Status
{
    public class ServiceStatus<T>
    {
        public Status Result { get; set; }
        public string? Message { get; set; }
        public T? ResultValue { get; set; }
    }
}
