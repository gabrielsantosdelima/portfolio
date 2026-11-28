using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Portfolio.Application.Common;
using Portfolio.Application.Projects;
using Portfolio.Application.Skills;
using Portfolio.Domain.Skills;

namespace Portfolio.Infrastructure.GitHub;

public sealed partial class CachedGitHubLanguageUsageProvider(
    IGitHubRepositoryProvider gitHubRepositoryProvider,
    IGitHubLanguageApiClient gitHubLanguageApiClient,
    HybridCache hybridCache,
    TimeProvider timeProvider,
    IOptions<GitHubOptions> gitHubOptions,
    ILogger<CachedGitHubLanguageUsageProvider> logger) : IGitHubLanguageUsageProvider
{
    private static readonly HybridCacheEntryOptions CacheOnlyReadEntryOptions = new()
    {
        Flags = HybridCacheEntryFlags.DisableUnderlyingData,
    };

    public async Task<Result<IReadOnlyList<LanguageByteCount>>> FetchLanguageByteCountsAsync(CancellationToken cancellationToken)
    {
        var cachedSnapshot = await ReadCachedSnapshotAsync(cancellationToken);

        if (cachedSnapshot is not null && IsSnapshotFresh(cachedSnapshot))
        {
            return Result<IReadOnlyList<LanguageByteCount>>.Success(cachedSnapshot.LanguageByteCounts);
        }

        var aggregateResult = await AggregateLanguageBytesAcrossRepositoriesAsync(cancellationToken);

        if (aggregateResult.IsSuccess)
        {
            await StoreSnapshotAsync(aggregateResult.Value, cancellationToken);
            return aggregateResult;
        }

        if (cachedSnapshot is null)
        {
            return aggregateResult;
        }

        LogServingStaleLanguageUsage(logger, gitHubOptions.Value.Username, cachedSnapshot.FetchedAt);

        return Result<IReadOnlyList<LanguageByteCount>>.Success(cachedSnapshot.LanguageByteCounts);
    }

    private string LanguageUsageSnapshotCacheKey => $"github:languages:{gitHubOptions.Value.Username}";

    private async Task<Result<IReadOnlyList<LanguageByteCount>>> AggregateLanguageBytesAcrossRepositoriesAsync(
        CancellationToken cancellationToken)
    {
        var fetchRepositoriesResult = await gitHubRepositoryProvider.FetchPublicRepositoriesAsync(cancellationToken);

        if (fetchRepositoriesResult.IsFailure)
        {
            return Result<IReadOnlyList<LanguageByteCount>>.Failure(SkillErrors.LanguageUsageUnavailable);
        }

        var totalBytesByLanguage = new Dictionary<string, long>(StringComparer.Ordinal);

        foreach (var portfolioRepository in fetchRepositoriesResult.Value.Where(repository => repository.IsEligibleForPortfolio))
        {
            var fetchLanguagesResult = await gitHubLanguageApiClient.FetchRepositoryLanguageBytesAsync(
                portfolioRepository.Name,
                cancellationToken);

            if (fetchLanguagesResult.IsFailure)
            {
                return Result<IReadOnlyList<LanguageByteCount>>.Failure(fetchLanguagesResult.Error);
            }

            AddRepositoryBytes(totalBytesByLanguage, fetchLanguagesResult.Value);
        }

        IReadOnlyList<LanguageByteCount> languageByteCounts =
        [
            .. totalBytesByLanguage.Select(languageEntry => new LanguageByteCount(languageEntry.Key, languageEntry.Value)),
        ];

        return Result<IReadOnlyList<LanguageByteCount>>.Success(languageByteCounts);
    }

    private static void AddRepositoryBytes(
        Dictionary<string, long> totalBytesByLanguage,
        IReadOnlyDictionary<string, long> repositoryBytesByLanguage)
    {
        foreach (var (language, byteCount) in repositoryBytesByLanguage)
        {
            totalBytesByLanguage[language] = totalBytesByLanguage.GetValueOrDefault(language) + byteCount;
        }
    }

    private async Task<GitHubLanguageUsageSnapshot?> ReadCachedSnapshotAsync(CancellationToken cancellationToken) =>
        await hybridCache.GetOrCreateAsync<GitHubLanguageUsageSnapshot?>(
            LanguageUsageSnapshotCacheKey,
            _ => ValueTask.FromResult<GitHubLanguageUsageSnapshot?>(null),
            CacheOnlyReadEntryOptions,
            cancellationToken: cancellationToken);

    private bool IsSnapshotFresh(GitHubLanguageUsageSnapshot cachedSnapshot) =>
        timeProvider.GetUtcNow() - cachedSnapshot.FetchedAt < gitHubOptions.Value.CacheDuration;

    private async Task StoreSnapshotAsync(IReadOnlyList<LanguageByteCount> languageByteCounts, CancellationToken cancellationToken)
    {
        var snapshotRetention = gitHubOptions.Value.StaleCacheRetention;
        var snapshotEntryOptions = new HybridCacheEntryOptions
        {
            Expiration = snapshotRetention,
            LocalCacheExpiration = snapshotRetention,
        };
        var freshSnapshot = new GitHubLanguageUsageSnapshot(languageByteCounts, timeProvider.GetUtcNow());

        await hybridCache.SetAsync(LanguageUsageSnapshotCacheKey, freshSnapshot, snapshotEntryOptions, cancellationToken: cancellationToken);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "GitHub is unavailable; serving cached language usage for user {GitHubUsername} fetched at {SnapshotFetchedAt}")]
    private static partial void LogServingStaleLanguageUsage(ILogger logger, string gitHubUsername, DateTimeOffset snapshotFetchedAt);
}
