using Portfolio.Application.Common;
using Portfolio.Domain.Projects;

namespace Portfolio.Application.Projects;

public sealed class ListPortfolioProjectsUseCase(IGitHubRepositoryProvider gitHubRepositoryProvider)
{
    public async Task<Result<IReadOnlyList<ProjectDto>>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var fetchRepositoriesResult = await gitHubRepositoryProvider.FetchPublicRepositoriesAsync(cancellationToken);

        return fetchRepositoriesResult.Map(SelectPortfolioProjectsOrderedByLastPushDescending);
    }

    private static IReadOnlyList<ProjectDto> SelectPortfolioProjectsOrderedByLastPushDescending(
        IReadOnlyList<GitHubRepository> gitHubRepositories) =>
    [
        .. gitHubRepositories
            .Where(gitHubRepository => gitHubRepository.IsEligibleForPortfolio)
            .OrderByDescending(gitHubRepository => gitHubRepository.LastPushedAt)
            .ThenBy(gitHubRepository => gitHubRepository.Name, StringComparer.OrdinalIgnoreCase)
            .Select(ProjectDto.FromGitHubRepository),
    ];
}
