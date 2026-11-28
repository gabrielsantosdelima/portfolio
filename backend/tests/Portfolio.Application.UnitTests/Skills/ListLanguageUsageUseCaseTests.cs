using Portfolio.Application.Common;
using Portfolio.Application.Skills;
using Portfolio.Domain.Skills;

namespace Portfolio.Application.UnitTests.Skills;

public sealed class ListLanguageUsageUseCaseTests
{
    private readonly IGitHubLanguageUsageProvider gitHubLanguageUsageProvider = Substitute.For<IGitHubLanguageUsageProvider>();

    [Fact]
    public async Task ExecuteAsync_ConvertsByteCountsToPercentagesLargestFirst()
    {
        GivenByteCounts(new("TypeScript", 250), new("C#", 750));

        var listUsageResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listUsageResult.Value.ShouldBe([new LanguageUsageDto("C#", 75.0m), new LanguageUsageDto("TypeScript", 25.0m)]);
    }

    [Fact]
    public async Task ExecuteAsync_RoundsPercentagesToOneDecimalPlace()
    {
        GivenByteCounts(new("C#", 1), new("SCSS", 2));

        var listUsageResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listUsageResult.Value.Select(usage => usage.Percentage).ShouldBe([66.7m, 33.3m]);
    }

    [Fact]
    public async Task ExecuteAsync_BreaksTiesByLanguageName()
    {
        GivenByteCounts(new("Zig", 10), new("Ada", 10));

        var listUsageResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listUsageResult.Value.Select(usage => usage.Language).ShouldBe(["Ada", "Zig"]);
    }

    [Fact]
    public async Task ExecuteAsync_IgnoresLanguagesWithoutBytes()
    {
        GivenByteCounts(new("C#", 100), new("Empty", 0));

        var listUsageResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listUsageResult.Value.Select(usage => usage.Language).ShouldBe(["C#"]);
    }

    [Fact]
    public async Task ExecuteAsync_WithoutAnyBytes_ReturnsEmptyList()
    {
        GivenByteCounts();

        var listUsageResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listUsageResult.Value.ShouldBeEmpty();
    }

    [Fact]
    public async Task ExecuteAsync_WhenProviderFails_ReturnsSameFailure()
    {
        gitHubLanguageUsageProvider.FetchLanguageByteCountsAsync(Arg.Any<CancellationToken>())
            .Returns(Result<IReadOnlyList<LanguageByteCount>>.Failure(SkillErrors.LanguageUsageUnavailable));

        var listUsageResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listUsageResult.Error.ShouldBe(SkillErrors.LanguageUsageUnavailable);
    }

    private ListLanguageUsageUseCase CreateUseCase() => new(gitHubLanguageUsageProvider);

    private void GivenByteCounts(params LanguageByteCount[] languageByteCounts) =>
        gitHubLanguageUsageProvider.FetchLanguageByteCountsAsync(Arg.Any<CancellationToken>())
            .Returns(Result<IReadOnlyList<LanguageByteCount>>.Success(languageByteCounts));
}
