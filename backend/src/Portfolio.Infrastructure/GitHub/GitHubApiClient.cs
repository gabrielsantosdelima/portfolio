using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using Portfolio.Application.Common;
using Portfolio.Domain.Projects;

namespace Portfolio.Infrastructure.GitHub;

public sealed partial class GitHubApiClient(
    HttpClient httpClient,
    IOptions<GitHubOptions> gitHubOptions,
    ILogger<GitHubApiClient> logger) : IGitHubApiClient
{
    public const string HttpClientName = "GitHubApi";

    private const int RepositoriesPerPage = 100;
    private const int MaximumNumberOfPagesToFetch = 10;

    private static readonly JsonSerializerOptions GitHubJsonSerializerOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
    };

    public async Task<Result<IReadOnlyList<GitHubRepository>>> FetchPublicRepositoriesAsync(CancellationToken cancellationToken)
    {
        try
        {
            var gitHubRepositories = await FetchAllRepositoryPagesAsync(cancellationToken);

            return Result<IReadOnlyList<GitHubRepository>>.Success(gitHubRepositories);
        }
        catch (Exception exception) when (IsGitHubUnavailabilityException(exception, cancellationToken))
        {
            LogGitHubRepositoriesUnavailable(logger, gitHubOptions.Value.Username, exception);

            return Result<IReadOnlyList<GitHubRepository>>.Failure(ProjectErrors.ProjectsSourceUnavailable);
        }
    }

    private async Task<IReadOnlyList<GitHubRepository>> FetchAllRepositoryPagesAsync(CancellationToken cancellationToken)
    {
        var collectedRepositories = new List<GitHubRepository>();

        for (var pageNumber = 1; pageNumber <= MaximumNumberOfPagesToFetch; pageNumber++)
        {
            var repositoryPage = await FetchRepositoryPageAsync(pageNumber, cancellationToken);
            collectedRepositories.AddRange(repositoryPage.Select(repositoryResponse => repositoryResponse.ToGitHubRepository()));

            if (repositoryPage.Count < RepositoriesPerPage)
            {
                break;
            }
        }

        return collectedRepositories;
    }

    private async Task<IReadOnlyList<GitHubRepositoryResponse>> FetchRepositoryPageAsync(int pageNumber, CancellationToken cancellationToken)
    {
        using var pageResponse = await httpClient.GetAsync(BuildRepositoryPageRelativeUrl(pageNumber), cancellationToken);
        pageResponse.EnsureSuccessStatusCode();

        var repositoryPage = await pageResponse.Content.ReadFromJsonAsync<List<GitHubRepositoryResponse>>(
            GitHubJsonSerializerOptions,
            cancellationToken);

        return repositoryPage ?? [];
    }

    private string BuildRepositoryPageRelativeUrl(int pageNumber)
    {
        var escapedUsername = Uri.EscapeDataString(gitHubOptions.Value.Username);

        return $"users/{escapedUsername}/repos?type=owner&sort=pushed&direction=desc&per_page={RepositoriesPerPage}&page={pageNumber}";
    }

    private static bool IsGitHubUnavailabilityException(Exception exception, CancellationToken cancellationToken) => exception switch
    {
        HttpRequestException => true,
        JsonException => true,
        ExecutionRejectedException => true,
        OperationCanceledException => !cancellationToken.IsCancellationRequested,
        _ => false,
    };

    [LoggerMessage(Level = LogLevel.Warning, Message = "GitHub repositories for user {GitHubUsername} could not be fetched")]
    private static partial void LogGitHubRepositoriesUnavailable(ILogger logger, string gitHubUsername, Exception exception);
}
