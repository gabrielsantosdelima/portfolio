using Portfolio.Application.Common;
using Portfolio.Domain.Errors;

namespace Portfolio.Application.UnitTests.Common;

public sealed class ResultTests
{
    private static readonly Error SampleUnavailableError = new("Sample.Unavailable", "Sample is unavailable.", ErrorCategory.Unavailable);

    [Fact]
    public void Success_ExposesValueAndIsSuccess()
    {
        var successfulResult = Result<int>.Success(42);

        successfulResult.IsSuccess.ShouldBeTrue();
        successfulResult.IsFailure.ShouldBeFalse();
        successfulResult.Value.ShouldBe(42);
        Should.Throw<InvalidOperationException>(() => successfulResult.Error);
    }

    [Fact]
    public void Failure_ExposesErrorAndIsFailure()
    {
        var failedResult = Result<int>.Failure(SampleUnavailableError);

        failedResult.IsFailure.ShouldBeTrue();
        failedResult.IsSuccess.ShouldBeFalse();
        failedResult.Error.ShouldBe(SampleUnavailableError);
        Should.Throw<InvalidOperationException>(() => failedResult.Value);
    }

    [Fact]
    public void Map_OnSuccess_TransformsValue()
    {
        var mappedResult = Result<int>.Success(21).Map(successValue => successValue * 2);

        mappedResult.Value.ShouldBe(42);
    }

    [Fact]
    public void Map_OnFailure_KeepsErrorWithoutInvokingMapping()
    {
        var wasMappingInvoked = false;

        var mappedResult = Result<int>.Failure(SampleUnavailableError).Map(successValue =>
        {
            wasMappingInvoked = true;
            return successValue * 2;
        });

        wasMappingInvoked.ShouldBeFalse();
        mappedResult.Error.ShouldBe(SampleUnavailableError);
    }

    [Fact]
    public void Match_InvokesBranchMatchingOutcome()
    {
        var successDescription = Result<int>.Success(7).Match(successValue => $"value {successValue}", failureError => failureError.Code);
        var failureDescription = Result<int>.Failure(SampleUnavailableError).Match(successValue => $"value {successValue}", failureError => failureError.Code);

        successDescription.ShouldBe("value 7");
        failureDescription.ShouldBe("Sample.Unavailable");
    }
}
