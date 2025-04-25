namespace BudgetTracker.Infrastructure.Status
{
    public enum Status
    {
        SUCCESS = 0,
        FAILURE = 1,
        VALIDATION_FAILURE = 2,
        CONFLICT = 3,
        NOT_FOUND = 4,
        INVALID_PARAMS = 5,
        ENTITY_FAILURE = 6
    }
}
