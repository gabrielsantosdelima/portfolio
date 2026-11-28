using Portfolio.Application.Common;

namespace Portfolio.Application.About;

public sealed class GetAboutProfileUseCase(IAboutProfileCatalog aboutProfileCatalog)
{
    public async Task<Result<AboutProfileDto>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var getProfileResult = await aboutProfileCatalog.GetProfileAsync(cancellationToken);

        return getProfileResult.Map(AboutProfileDto.FromAboutProfile);
    }
}
