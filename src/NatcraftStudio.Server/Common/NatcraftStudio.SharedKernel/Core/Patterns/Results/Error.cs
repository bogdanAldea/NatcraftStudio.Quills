namespace NatcraftStudio.SharedKernel.Core.Patterns.Results;

public class Error
{
    internal Error(ErrorCode code)
    {
        Code = code;
    }
    
    internal Error(ErrorCode code, string message)
    {
        Code = code;
        Message = message;
    }

    internal Error(ErrorCode code, string message, Exception exception)
    {
        Code = code;
        Message = message;
        Exception = exception;
    }
    
    public ErrorCode Code { get; }
    public string Message { get; }
    public Exception Exception { get; set; }
    
    internal static readonly Error None = new Error(ErrorCode.None);
    
    public static Error NotFoundError(string message) 
        => new Error(ErrorCode.NotFoundError, message);
    
    public static Error NotFoundError(string message, Exception exception) 
        => new Error(ErrorCode.NotFoundError, message, exception);
    
    public static Error ValidationError(string message, Exception exception)
        => new Error(ErrorCode.ValidationError, message, exception);
    
    public static Error InternalServerError(string message, Exception exception)
        => new Error(ErrorCode.InternalServerError, message, exception);
}

public enum ErrorCode
{
    None = 0,
    NotFoundError = 1,
    ValidationError = 2,
    InternalServerError = 3
}