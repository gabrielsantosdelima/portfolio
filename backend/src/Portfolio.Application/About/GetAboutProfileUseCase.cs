using Portfolio.Application.Common;
using Portfolio.Domain.About;

namespace Portfolio.Application.About;

public sealed class GetAboutProfileUseCase(
    IAboutProfileCatalog aboutProfileCatalog,
    IProfilePhotoStorage profilePhotoStorage)
{
    public const string UploadedPhotoPath = "/api/about/photo";

    public async Task<Result<AboutProfileDto>> ExecuteAsync(CancellationToken cancellationToken, ContentLanguage contentLanguage = ContentLanguage.English)
    {
        var getProfileResult = await aboutProfileCatalog.GetProfileAsync(cancellationToken, contentLanguage);
        if (!getProfileResult.IsSuccess)
        {
            return getProfileResult.Map(AboutProfileDto.FromAboutProfile);
        }

        var profile = await PreferUploadedPhotoAsync(getProfileResult.Value, cancellationToken);

        return Result<AboutProfileDto>.Success(AboutProfileDto.FromAboutProfile(profile));
    }

    private async Task<AboutProfile> PreferUploadedPhotoAsync(AboutProfile profile, CancellationToken cancellationToken)
    {
        var uploadedPhoto = await profilePhotoStorage.OpenCurrentPhotoAsync(cancellationToken);
        if (uploadedPhoto is null)
        {
            return profile;
        }

        await uploadedPhoto.Content.DisposeAsync();

        return profile with { PhotoPath = $"{UploadedPhotoPath}?v={uploadedPhoto.ModifiedAt.ToUnixTimeMilliseconds()}" };
    }
}
