using Portfolio.Application.Common;
using Portfolio.Domain.Experience;

namespace Portfolio.Application.Experience;

public sealed class ListExperienceTimelineUseCase(IExperienceCatalog experienceCatalog)
{
    public async Task<Result<IReadOnlyList<ExperienceEntryDto>>> ExecuteAsync(CancellationToken cancellationToken, ContentLanguage contentLanguage = ContentLanguage.English)
    {
        var listEntriesResult = await experienceCatalog.ListAllEntriesAsync(cancellationToken, contentLanguage);

        return listEntriesResult.Map(OrderNewestFirst);
    }

    private static IReadOnlyList<ExperienceEntryDto> OrderNewestFirst(IReadOnlyList<ExperienceEntry> experienceEntries) =>
    [
        .. experienceEntries
            .OrderByDescending(experienceEntry => experienceEntry.IsCurrent)
            .ThenByDescending(experienceEntry => experienceEntry.StartDate)
            .Select(ExperienceEntryDto.FromExperienceEntry),
    ];
}
