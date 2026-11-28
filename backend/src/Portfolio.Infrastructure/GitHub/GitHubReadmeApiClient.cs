using System.Net;
using System.Net.Http.Headers;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using Portfolio.Application.Common;
using Portfolio.Domain.Projects;

namespace Portfolio.Infrastructure.GitHub;

public sealed partial class GitHubReadmeApiClient(
    HttpClient httpClient,
    IOptions<GitHubOptions> gitHubOptions,
    ILogger<GitHubReadmeApiClient> logger) : IGitHubReadmeApiClient
{
    public const string HttpClientName = "GitHubReadmeApi";

    private const string GitHubRawMediaType = "application/vnd.github.raw+json";

    public async Task<Result<string>> FetchReadmeMarkdownAsync(string repositoryName, CancellationToken cancellationToken)
    {
        try
        {
            using var readmeRequest = BuildReadmeRequest(repositoryName);
            using var readmeResponse = await httpClient.SendAsync(readmeRequest, cancellationToken);

            if (readmeResponse.StatusCode == HttpStatusCode.NotFound)
            {
                return Result<string>.Failure(ProjectErrors.ReadmeNotFound);
            }

            readmeResponse.EnsureSuccessStatusCode();

            return Result<string>.Success(await readmeResponse.Content.ReadAsStringAsync(cancellationToken));
        }
        catch (Exception exception) when (IsGitHubUnavailabilityException(exception, cancellationToken))
        {
            LogReadmeUnavailable(logger, repositoryName, exception);

            return Result<string>.Failure(ProjectErrors.ProjectsSourceUnavailable);
        }
    }

    private HttpRequestMessage BuildReadmeRequest(string repositoryName)
    {
        var escapedUsername = Uri.EscapeDataString(gitHubOptions.Value.Username);
        var escapedRepositoryName = Uri.EscapeDataString(repositoryName);
        var readmeRequest = new HttpRequestMessage(HttpMethod.Get, $"repos/{escapedUsername}/{escapedRepositoryName}/readme");
        readmeRequest.Headers.Accept.Add(new MediaTypeWithQualityHeaderValue(GitHubRawMediaType));

        return readmeRequest;
    }

    private static bool IsGitHubUnavailabilityException(Exception exception, CancellationToken cancellationToken) => exception switch
    {
        HttpRequestException => true,
        ExecutionRejectedException => true,
        OperationCanceledException => !cancellationToken.IsCancellationRequested,
        _ => false,
    };

    [LoggerMessage(Level = LogLevel.Warning, Message = "GitHub README for repository {RepositoryName} could not be fetched")]
    private static partial void LogReadmeUnavailable(ILogger logger, string repositoryName, Exception exception);
}
