using Portfolio.Infrastructure.GitHub;

namespace Portfolio.Infrastructure.UnitTests.GitHub;

public sealed class GitHubRepositoryResponseTests
{
    private static readonly DateTimeOffset RepositoryCreatedAt = new(2025, 1, 10, 8, 0, 0, TimeSpan.Zero);
    private static readonly DateTimeOffset RepositoryPushedAt = new(2026, 11, 20, 18, 30, 0, TimeSpan.Zero);

    [Fact]
    public void ToGitHubRepository_MapsAllFields()
    {
        var repositoryResponse = CreateRepositoryResponse(homepage: "https://octocat.dev");

        var gitHubRepository = repositoryResponse.ToGitHubRepository();

        gitHubRepository.Name.ShouldBe("portfolio");
        gitHubRepository.Description.ShouldBe("Personal portfolio");
        gitHubRepository.PrimaryLanguage.ShouldBe("C#");
        gitHubRepository.Topics.ShouldBe(["dotnet", "angular"]);
        gitHubRepository.StarCount.ShouldBe(5);
        gitHubRepository.RepositoryUrl.ShouldBe(new Uri("https://github.com/octocat/portfolio"));
        gitHubRepository.HomepageUrl.ShouldBe(new Uri("https://octocat.dev"));
        gitHubRepository.LastPushedAt.ShouldBe(RepositoryPushedAt);
        gitHubRepository.IsFork.ShouldBeFalse();
        gitHubRepository.IsArchived.ShouldBeFalse();
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("not a url")]
    [InlineData("ftp://octocat.dev/files")]
    [InlineData("/relative/path")]
    public void ToGitHubRepository_WithMissingOrInvalidHomepage_HasNoHomepageUrl(string? homepage)
    {
        var gitHubRepository = CreateRepositoryResponse(homepage: homepage).ToGitHubRepository();

        gitHubRepository.HomepageUrl.ShouldBeNull();
    }

    [Fact]
    public void ToGitHubRepository_WithoutPushDate_FallsBackToCreationDate()
    {
        var gitHubRepository = (CreateRepositoryResponse() with { PushedAt = null }).ToGitHubRepository();

        gitHubRepository.LastPushedAt.ShouldBe(RepositoryCreatedAt);
    }

    [Fact]
    public void ToGitHubRepository_WithBlankDescriptionAndLanguageAndNoTopics_NormalizesToEmptyValues()
    {
        var repositoryResponse = CreateRepositoryResponse() with { Description = "  ", Language = "", Topics = null };

        var gitHubRepository = repositoryResponse.ToGitHubRepository();

        gitHubRepository.Description.ShouldBeNull();
        gitHubRepository.PrimaryLanguage.ShouldBeNull();
        gitHubRepository.Topics.ShouldBeEmpty();
    }

    private static GitHubRepositoryResponse CreateRepositoryResponse(string? homepage = null) => new(
        "portfolio",
        "Personal portfolio",
        "C#",
        ["dotnet", "angular"],
        5,
        new Uri("https://github.com/octocat/portfolio"),
        homepage,
        RepositoryPushedAt,
        RepositoryCreatedAt,
        false,
        false);
}
