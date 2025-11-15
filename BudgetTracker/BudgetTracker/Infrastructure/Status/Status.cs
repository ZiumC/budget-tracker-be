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
        ENTITY_FAILURE = 6,
        EMAIL_NOT_CONFIRMED = 7,
        UNAUTHORIZED = 8,
        AUTHENTICATED = 9,
        FORBIDDEN = 10,
        INVALID_REFRESH_TOKEN = 11,
        SUSPENDED = 13,
        EXPIRED = 14,
        NOT_EXPIRED = 15,
        OTP_NOT_FOUND = 16,
        OTP_INVALID_CODE = 17,
        OTP_ALREADY_ACTIVE = 18,
        OTP_ALREADY_DISABLED = 19,
        EMAIL_SEND = 20,
        SUCCESS_VERIFY_OTP = 21,
        LOCKED = 22,
        INVALID_OPERATION = 23,
        PASS_NOT_CONFIRMED = 24
    }
}
