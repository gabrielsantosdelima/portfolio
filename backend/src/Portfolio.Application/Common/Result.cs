using Portfolio.Domain.Errors;

namespace Portfolio.Application.Common;

public sealed class Result<TValue>
{
    private readonly TValue? successValue;
    private readonly Error? failureError;

    private Result(TValue successValue)
    {
        IsSuccess = true;
        this.successValue = successValue;
    }

    private Result(Error failureError)
    {
        IsSuccess = false;
        this.failureError = failureError;
    }

    public bool IsSuccess { get; }

    public bool IsFailure => !IsSuccess;

    public TValue Value => IsSuccess
        ? successValue!
        : throw new InvalidOperationException("A failed result has no value.");

    public Error Error => IsFailure
        ? failureError!
        : throw new InvalidOperationException("A successful result has no error.");

    public static Result<TValue> Success(TValue successValue) => new(successValue);

    public static Result<TValue> Failure(Error failureError) => new(failureError);

    public Result<TMappedValue> Map<TMappedValue>(Func<TValue, TMappedValue> mapSuccessValue) => IsSuccess
        ? Result<TMappedValue>.Success(mapSuccessValue(Value))
        : Result<TMappedValue>.Failure(Error);

    public TOutput Match<TOutput>(Func<TValue, TOutput> onSuccess, Func<Error, TOutput> onFailure) => IsSuccess
        ? onSuccess(Value)
        : onFailure(Error);
}
