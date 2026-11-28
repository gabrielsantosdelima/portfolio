using Portfolio.Application.Common;
using Portfolio.Domain.Skills;

namespace Portfolio.Application.Skills;

public sealed class ListLanguageUsageUseCase(IGitHubLanguageUsageProvider gitHubLanguageUsageProvider)
{
    private const int PercentageDecimalPlaces = 1;

    public async Task<Result<IReadOnlyList<LanguageUsageDto>>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var fetchLanguageUsageResult = await gitHubLanguageUsageProvider.FetchLanguageByteCountsAsync(cancellationToken);

        return fetchLanguageUsageResult.Map(ConvertToPercentagesOrderedByUsage);
    }

    private static IReadOnlyList<LanguageUsageDto> ConvertToPercentagesOrderedByUsage(
        IReadOnlyList<LanguageByteCount> languageByteCounts)
    {
        var totalByteCount = languageByteCounts.Sum(languageByteCount => languageByteCount.ByteCount);

        if (totalByteCount <= 0)
        {
            return [];
        }

        return
        [
            .. languageByteCounts
                .Where(languageByteCount => languageByteCount.ByteCount > 0)
                .OrderByDescending(languageByteCount => languageByteCount.ByteCount)
                .ThenBy(languageByteCount => languageByteCount.Language, StringComparer.OrdinalIgnoreCase)
                .Select(languageByteCount => new LanguageUsageDto(
                    languageByteCount.Language,
                    Math.Round((decimal)languageByteCount.ByteCount * 100 / totalByteCount, PercentageDecimalPlaces))),
        ];
    }
}
