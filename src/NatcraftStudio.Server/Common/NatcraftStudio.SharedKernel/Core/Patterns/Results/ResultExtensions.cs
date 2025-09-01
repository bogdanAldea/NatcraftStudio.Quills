namespace NatcraftStudio.SharedKernel.Core.Patterns.Results;

public static class ResultExtensions
{
    public static Result<TOut> FromRequest<TIn, TOut>(this Result<TIn> result, Func<TIn, TOut> func)
    {
        return result.IsSuccess
            ? Result<TOut>.Success(func(result.Payload.Value!))
            : Result<TOut>.Failure(result.Error);
    }
    
    public static async Task<Result<TOut>> Execute<TIn, TOut>(this Result<TIn> result, Func<TIn, Task<Result<TOut>>> func)
    {
        return result.IsSuccess
            ? await func(result.Payload.Value!)
            : Result<TOut>.Failure(result.Error);
    }

    public static async Task<TOut> ToResponse<TIn, TOut>(this Task<Result<TIn>> resultTask, Func<TIn, TOut> onSuccess, Func<Error, TOut> onFailure)
    {
        var result = await resultTask;
        
        return result.IsSuccess
            ? onSuccess(result.Payload.Value!)
            : onFailure(result.Error);
    }
}