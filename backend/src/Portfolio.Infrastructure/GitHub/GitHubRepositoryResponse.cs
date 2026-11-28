using Portfolio.Domain.Projects;

namespace Portfolio.Infrastructure.GitHub;

public sealed record GitHubRepositoryResponse(
    string Name,
    string? Description,
    string? Language,
    IReadOnlyList<string>? Topics,
    int StargazersCount,
    Uri HtmlUrl,
    string? Homepage,
    DateTimeOffset? PushedAt,
    DateTimeOffset CreatedAt,
    bool Fork,
    bool Archived)
{
    public GitHubRepository ToGitHubRepository() => new(
        Name,
        NullIfBlank(Description),
        NullIfBlank(Language),
        Topics ?? [],
        StargazersCount,
        HtmlUrl,
        ParseAbsoluteWebUrlOrNull(Homepage),
        PushedAt ?? CreatedAt,
        Fork,
        Archived);

    private static string? NullIfBlank(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();

    private static Uri? ParseAbsoluteWebUrlOrNull(string? candidateUrl)
    {
        if (string.IsNullOrWhiteSpace(candidateUrl))
        {
            return null;
        }

        var isAbsoluteUrl = Uri.TryCreate(candidateUrl.Trim(), UriKind.Absolute, out var parsedUrl);
        var isWebScheme = isAbsoluteUrl && (parsedUrl!.Scheme == Uri.UriSchemeHttps || parsedUrl.Scheme == Uri.UriSchemeHttp);

        return isWebScheme ? parsedUrl : null;
    }
}
