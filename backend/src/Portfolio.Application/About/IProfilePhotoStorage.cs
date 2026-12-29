namespace Portfolio.Application.About;

public interface IProfilePhotoStorage
{
    Task<ProfilePhoto?> OpenCurrentPhotoAsync(CancellationToken cancellationToken);
}
