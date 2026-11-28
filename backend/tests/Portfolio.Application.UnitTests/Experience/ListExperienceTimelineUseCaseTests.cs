using Portfolio.Application.Common;
using Portfolio.Application.Experience;
using Portfolio.Domain.Experience;

namespace Portfolio.Application.UnitTests.Experience;

public sealed class ListExperienceTimelineUseCaseTests
{
    private readonly IExperienceCatalog experienceCatalog = Substitute.For<IExperienceCatalog>();

    [Fact]
    public async Task ExecuteAsync_OrdersCurrentEntriesFirstThenNewestStartDate()
    {
        GivenEntries(
            CreateEntry("old-job", new DateOnly(2018, 1, 1), new DateOnly(2020, 1, 1)),
            CreateEntry("recent-ended", new DateOnly(2022, 1, 1), new DateOnly(2023, 1, 1)),
            CreateEntry("ongoing", new DateOnly(2021, 1, 1), null));

        var listTimelineResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listTimelineResult.Value.Select(entry => entry.Title).ShouldBe(["ongoing", "recent-ended", "old-job"]);
    }

    [Fact]
    public async Task ExecuteAsync_MapsEveryFieldIncludingLowercaseKindAndCurrentFlag()
    {
        GivenEntries(new ExperienceEntry(
            ExperienceKind.Education,
            "BSc",
            "University",
            "Lisbon",
            new DateOnly(2017, 2, 1),
            null,
            "Studied things",
            ["Thesis"]));

        var listTimelineResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listTimelineResult.Value.ShouldHaveSingleItem().ShouldBeEquivalentTo(new ExperienceEntryDto(
            "education",
            "BSc",
            "University",
            "Lisbon",
            new DateOnly(2017, 2, 1),
            null,
            true,
            "Studied things",
            ["Thesis"]));
    }

    [Fact]
    public async Task ExecuteAsync_WhenCatalogFails_ReturnsSameFailure()
    {
        experienceCatalog.ListAllEntriesAsync(Arg.Any<CancellationToken>())
            .Returns(Result<IReadOnlyList<ExperienceEntry>>.Failure(ExperienceErrors.ExperienceDataUnavailable));

        var listTimelineResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listTimelineResult.Error.ShouldBe(ExperienceErrors.ExperienceDataUnavailable);
    }

    private ListExperienceTimelineUseCase CreateUseCase() => new(experienceCatalog);

    private void GivenEntries(params ExperienceEntry[] experienceEntries) =>
        experienceCatalog.ListAllEntriesAsync(Arg.Any<CancellationToken>())
            .Returns(Result<IReadOnlyList<ExperienceEntry>>.Success(experienceEntries));

    private static ExperienceEntry CreateEntry(string title, DateOnly startDate, DateOnly? endDate) =>
        new(ExperienceKind.Work, title, "Company", null, startDate, endDate, null, []);
}
