using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using Portfolio.Application.Common;
using Portfolio.Domain.Skills;

namespace Portfolio.Infrastructure.GitHub;

public sealed partial class GitHubLanguageApiClient(
    HttpClient httpClient,
    IOptions<GitHubOptions> gitHubOptions,
    ILogger<GitHubLanguageApiClient> logger) : IGitHubLanguageApiClient
{
    public const string HttpClientName = "GitHubLanguageApi";

    public async Task<Result<IReadOnlyDictionary<string, long>>> FetchRepositoryLanguageBytesAsync(
        string repositoryName,
        CancellationToken cancellationToken)
    {
        try
        {
            var languagesPath = BuildLanguagesRelativeUrl(repositoryName);
            var languageBytes = await httpClient.GetFromJsonAsync<Dictionary<string, long>>(languagesPath, cancellationToken);

            return Result<IReadOnlyDictionary<string, long>>.Success(languageBytes ?? []);
        }
        catch (Exception exception) when (IsGitHubUnavailabilityException(exception, cancellationToken))
        {
            LogLanguagesUnavailable(logger, repositoryName, exception);

            return Result<IReadOnlyDictionary<string, long>>.Failure(SkillErrors.LanguageUsageUnavailable);
        }
    }

    private string BuildLanguagesRelativeUrl(string repositoryName)
    {
        var escapedUsername = Uri.EscapeDataString(gitHubOptions.Value.Username);
        var escapedRepositoryName = Uri.EscapeDataString(repositoryName);

        return $"repos/{escapedUsername}/{escapedRepositoryName}/languages";
    }

    private static bool IsGitHubUnavailabilityException(Exception exception, CancellationToken cancellationToken) => exception switch
    {
        HttpRequestException => true,
        JsonException => true,
        ExecutionRejectedException => true,
        OperationCanceledException => !cancellationToken.IsCancellationRequested,
        _ => false,
    };

    [LoggerMessage(Level = LogLevel.Warning, Message = "GitHub languages for repository {RepositoryName} could not be fetched")]
    private static partial void LogLanguagesUnavailable(ILogger logger, string repositoryName, Exception exception);
}
