namespace NatcraftStudio.SharedKernel.Core.Patterns.Results;

public class Result<T>
{
    private Result(Payload<T> payload)
    {
        IsSuccess = true;
        Payload = payload;
        Error = Error.None;
    }

    private Result(Error error)
    {
        IsSuccess = false;
        Error = error;
        Payload = Payload<T>.None;
    }
    
    public bool IsSuccess { get; }
    public bool IsFailure => !IsSuccess;
    public Error Error { get; }
    public Payload<T> Payload { get; set; }
    
    public static Result<T> Success(T value) => new Result<T>(new Payload<T>(value));
    public static Result<T> Failure(Error error) => new Result<T>(error);
}