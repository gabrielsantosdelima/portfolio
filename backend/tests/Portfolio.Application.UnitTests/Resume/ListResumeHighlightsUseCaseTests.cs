using Portfolio.Application.Resume;
using Portfolio.Domain.Resume;

namespace Portfolio.Application.UnitTests.Resume;

public sealed class ListResumeHighlightsUseCaseTests
{
    private const string ResumeText = """
        Summary
        Reduced response time from 900ms to 100ms in the summary only.
        Experience
        Acme Corp | Lisbon, Portugal          May 2026 – Present
        • Sustained 80%+ test coverage.
        • Applied caching to reduce average response time from 630ms to
        180ms under peak load.
        • Reduced incidents by 50%.
        Skills: C#, Redis.
        Contoso | Remote          May 2025 – April 2026
        • Worked on the credit card authorization system at roughly 7 million
        transactions a day.
        • Handled duplicate authorizations from terminal retries.
        • Reduced processing time by 30%.
        Skills: COBOL.
        Globex | Remote          June 2024 – April 2026
        • Optimized routines, reducing processing time by 30% for high volume.
        Skills: SQL.
        Initech | Remote          March 2022 – May 2024
        • Improved throughput by 15%.
        Umbrella | Remote          January 2021 – February 2022
        • Shortened release cycles in 40% with containers.
        Hooli | Remote          January 2020 – December 2020
        • Cut costs by 10%.
        Education
        • Lowered nothing by 99%.
        """;

    private readonly IResumeTextReader resumeTextReader = Substitute.For<IResumeTextReader>();

    [Fact]
    public async Task ExecuteAsync_FeaturesTheDailyCardVolumeWithTheBulletThatFollowsIt()
    {
        GivenResumeText(ResumeText);

        var highlightsResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        var volumeHighlight = highlightsResult.Value.VolumeHighlight.ShouldNotBeNull();
        volumeHighlight.Organization.ShouldBe("Contoso");
        volumeHighlight.MillionsOfDailyTransactions.ShouldBe(7);
        volumeHighlight.Statements.ShouldBe(
        [
            "Worked on the credit card authorization system at roughly 7 million transactions a day.",
            "Handled duplicate authorizations from terminal retries.",
        ]);
    }

    [Fact]
    public async Task ExecuteAsync_ReturnsTheFirstReductionOfTwoEmployersOtherThanTheFeaturedOne()
    {
        GivenResumeText(ResumeText);

        var highlightsResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        highlightsResult.Value.ImprovementHighlights.ShouldBe(
        [
            new ResumeHighlightDto(
                "Acme Corp",
                "Applied caching to reduce average response time from 630ms to 180ms under peak load.",
                71,
                630,
                180),
            new ResumeHighlightDto(
                "Globex", "Optimized routines, reducing processing time by 30% for high volume.", 30, null, null),
        ]);
    }

    [Fact]
    public async Task ExecuteAsync_WhenTheResumeHasNoExperienceSection_ReturnsNoHighlights()
    {
        GivenResumeText("Summary\nReduced costs by 30% on 5 million credit card transactions a day.");

        var highlightsResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        highlightsResult.Value.VolumeHighlight.ShouldBeNull();
        highlightsResult.Value.ImprovementHighlights.ShouldBeEmpty();
    }

    [Fact]
    public async Task ExecuteAsync_WhenResumeIsMissing_ReturnsNotFoundFailure()
    {
        GivenResumeText(null);

        var highlightsResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        highlightsResult.Error.ShouldBe(ResumeErrors.ResumeNotFound);
    }

    private void GivenResumeText(string? resumeText) =>
        resumeTextReader.ReadCurrentResumeTextAsync(Arg.Any<CancellationToken>()).Returns(resumeText);

    private ListResumeHighlightsUseCase CreateUseCase() => new(resumeTextReader);
}
