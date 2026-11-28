using Portfolio.Application.Common;
using Portfolio.Domain.Projects;

namespace Portfolio.Application.Projects;

public sealed class GetProjectReadmeUseCase(
    IGitHubRepositoryProvider gitHubRepositoryProvider,
    IGitHubReadmeProvider gitHubReadmeProvider,
    IMarkdownRenderer markdownRenderer)
{
    public async Task<Result<ProjectReadmeDto>> ExecuteAsync(string repositoryName, CancellationToken cancellationToken)
    {
        var fetchRepositoriesResult = await gitHubRepositoryProvider.FetchPublicRepositoriesAsync(cancellationToken);

        if (fetchRepositoriesResult.IsFailure)
        {
            return Result<ProjectReadmeDto>.Failure(fetchRepositoriesResult.Error);
        }

        var portfolioRepository = fetchRepositoriesResult.Value.FirstOrDefault(gitHubRepository =>
            gitHubRepository.IsEligibleForPortfolio
            && string.Equals(gitHubRepository.Name, repositoryName, StringComparison.OrdinalIgnoreCase));

        if (portfolioRepository is null)
        {
            return Result<ProjectReadmeDto>.Failure(ProjectErrors.ProjectNotFound);
        }

        var fetchReadmeResult = await gitHubReadmeProvider.FetchReadmeMarkdownAsync(portfolioRepository.Name, cancellationToken);

        return fetchReadmeResult.Map(readmeMarkdown => new ProjectReadmeDto(
            portfolioRepository.Name,
            portfolioRepository.Description,
            portfolioRepository.RepositoryUrl,
            portfolioRepository.HomepageUrl,
            markdownRenderer.RenderToSanitizedHtml(readmeMarkdown)));
    }
}
