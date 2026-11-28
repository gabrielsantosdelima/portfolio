using Portfolio.Application.Common;

namespace Portfolio.Application.About;

public sealed class GetAboutProfileUseCase(IAboutProfileCatalog aboutProfileCatalog)
{
    public async Task<Result<AboutProfileDto>> ExecuteAsync(CancellationToken cancellationToken, ContentLanguage contentLanguage = ContentLanguage.English)
    {
        var getProfileResult = await aboutProfileCatalog.GetProfileAsync(cancellationToken, contentLanguage);

        return getProfileResult.Map(AboutProfileDto.FromAboutProfile);
    }
}
