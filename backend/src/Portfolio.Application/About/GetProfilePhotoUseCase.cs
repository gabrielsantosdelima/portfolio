using Portfolio.Application.Common;
using Portfolio.Domain.About;

namespace Portfolio.Application.About;

public sealed class GetProfilePhotoUseCase(IProfilePhotoStorage profilePhotoStorage)
{
    public async Task<Result<ProfilePhoto>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var profilePhoto = await profilePhotoStorage.OpenCurrentPhotoAsync(cancellationToken);

        return profilePhoto is null
            ? Result<ProfilePhoto>.Failure(AboutErrors.ProfilePhotoNotFound)
            : Result<ProfilePhoto>.Success(profilePhoto);
    }
}
