using Portfolio.Domain.Projects;

namespace Portfolio.Domain.UnitTests.Projects;

public sealed class GitHubRepositoryTests
{
    [Theory]
    [InlineData(false, false, true)]
    [InlineData(true, false, false)]
    [InlineData(false, true, false)]
    [InlineData(true, true, false)]
    public void IsEligibleForPortfolio_DependsOnForkAndArchivedFlags(bool isFork, bool isArchived, bool expectedEligibility)
    {
        var gitHubRepository = new GitHubRepository(
            "portfolio",
            "Personal portfolio",
            "C#",
            ["dotnet"],
            3,
            new Uri("https://github.com/octocat/portfolio"),
            null,
            new DateTimeOffset(2026, 11, 1, 0, 0, 0, TimeSpan.Zero),
            isFork,
            isArchived);

        gitHubRepository.IsEligibleForPortfolio.ShouldBe(expectedEligibility);
    }
}
