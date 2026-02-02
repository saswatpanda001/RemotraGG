namespace Remotra.Core.Exceptions;

public class DomainException : Exception
{
    public string Code { get; }

    public DomainException(string message, string code = "DOMAIN_ERROR") : base(message)
    {
        Code = code;
    }

    public DomainException(string message, string code, Exception innerException) : base(message, innerException)
    {
        Code = code;
    }
}

public class NotFoundException : DomainException
{
    public NotFoundException(string entityName, object key)
        : base($"{entityName} with key '{key}' was not found.", "NOT_FOUND")
    {
    }

    public NotFoundException(string message) : base(message, "NOT_FOUND")
    {
    }
}

public class ValidationException : DomainException
{
    public IDictionary<string, string[]> Errors { get; }

    public ValidationException(IDictionary<string, string[]> errors)
        : base("One or more validation errors occurred.", "VALIDATION_ERROR")
    {
        Errors = errors;
    }

    public ValidationException(string propertyName, string errorMessage)
        : base($"Validation error: {errorMessage}", "VALIDATION_ERROR")
    {
        Errors = new Dictionary<string, string[]>
        {
            { propertyName, new[] { errorMessage } }
        };
    }
}

public class UnauthorizedException : DomainException
{
    public UnauthorizedException(string message = "You are not authorized to perform this action.")
        : base(message, "UNAUTHORIZED")
    {
    }
}

public class ForbiddenException : DomainException
{
    public ForbiddenException(string message = "You do not have permission to access this resource.")
        : base(message, "FORBIDDEN")
    {
    }
}

public class ConflictException : DomainException
{
    public ConflictException(string message) : base(message, "CONFLICT")
    {
    }
}

public class PaymentException : DomainException
{
    public PaymentException(string message) : base(message, "PAYMENT_ERROR")
    {
    }
}

public class EscrowException : DomainException
{
    public EscrowException(string message) : base(message, "ESCROW_ERROR")
    {
    }
}

public class InsufficientBalanceException : DomainException
{
    public decimal RequiredAmount { get; }
    public decimal AvailableAmount { get; }

    public InsufficientBalanceException(decimal required, decimal available)
        : base($"Insufficient balance. Required: {required}, Available: {available}", "INSUFFICIENT_BALANCE")
    {
        RequiredAmount = required;
        AvailableAmount = available;
    }
}

public class RateLimitException : DomainException
{
    public TimeSpan RetryAfter { get; }

    public RateLimitException(TimeSpan retryAfter)
        : base($"Rate limit exceeded. Please try again after {retryAfter.TotalSeconds} seconds.", "RATE_LIMIT")
    {
        RetryAfter = retryAfter;
    }
}
