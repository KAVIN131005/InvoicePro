using InvoicePro.Common.Constants;

namespace InvoicePro.Common.Exceptions;

public abstract class AppException : Exception
{
    public string ErrorCode { get; }
    public int StatusCode { get; }

    protected AppException(string errorCode, string message, int statusCode)
        : base(message)
    {
        ErrorCode = errorCode;
        StatusCode = statusCode;
    }
}

public sealed class NotFoundException : AppException
{
    public NotFoundException(string message)
        : base(ErrorCodes.NotFound, message, 404) { }
}

public sealed class BusinessRuleException : AppException
{
    public BusinessRuleException(string message)
        : base(ErrorCodes.BusinessRuleViolation, message, 400) { }
}

public sealed class DuplicateResourceException : AppException
{
    public DuplicateResourceException(string message)
        : base(ErrorCodes.DuplicateResource, message, 409) { }
}
