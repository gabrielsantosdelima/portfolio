using System.ComponentModel;
using Portfolio.Domain.Projects;

namespace Portfolio.Infrastructure.GitHub;

[ImmutableObject(true)]
public sealed record GitHubRepositorySnapshot(IReadOnlyList<GitHubRepository> Repositories, DateTimeOffset FetchedAt);
