namespace NatcraftStudio.Core.SharedKernel.Core.Results;

public static class ResultExtensions
{
    public static async Task<Result<TOut>> Execute<TIn, TOut>(this Result<TIn> result, Func<TIn, Task<Result<TOut>>> func)
    {
        return result.IsSuccess
            ? await func(result.Payload.Value!)
            : Result<TOut>.Failure(result.Error);
    }

    public static async Task<TOut> ToResponse<TIn, TOut>(this Task<Result<TIn>> resultTask, Func<Payload<TIn>, TOut> onSuccess, Func<Error, TOut> onFailure)
    {
        var result = await resultTask;
        
        return result.IsSuccess
            ? onSuccess(result.Payload)
            : onFailure(result.Error);
    }

    public static TOut ToResponse<TIn, TOut>(this Result<TIn> result, Func<TIn, TOut> onSuccess,
        Func<Error, TOut> onFailure)
    {
        return result.IsSuccess
            ? onSuccess(result.Payload.Value!)
            : onFailure(result.Error);
    }
}