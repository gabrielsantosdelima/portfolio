using System.ComponentModel;
using Portfolio.Domain.Skills;

namespace Portfolio.Infrastructure.GitHub;

[ImmutableObject(true)]
public sealed record GitHubLanguageUsageSnapshot(IReadOnlyList<LanguageByteCount> LanguageByteCounts, DateTimeOffset FetchedAt);
