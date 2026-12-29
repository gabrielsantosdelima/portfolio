using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Portfolio.Application.About;

namespace Portfolio.Infrastructure.About;

public sealed class FileSystemProfilePhotoStorage(
    IOptions<ProfilePhotoOptions> profilePhotoOptions,
    IHostEnvironment hostEnvironment) : IProfilePhotoStorage
{
    private const int SignatureLength = 12;

    public async Task<ProfilePhoto?> OpenCurrentPhotoAsync(CancellationToken cancellationToken)
    {
        var photoFilePath = Path.GetFullPath(profilePhotoOptions.Value.FilePath, hostEnvironment.ContentRootPath);
        var photoContent = TryOpenForReading(photoFilePath);
        if (photoContent is null)
        {
            return null;
        }

        var signature = new byte[SignatureLength];
        var signatureLength = await photoContent.ReadAtLeastAsync(
            signature, SignatureLength, throwOnEndOfStream: false, cancellationToken);
        var contentType = DetectImageContentType(signature.AsSpan(0, signatureLength));
        if (contentType is null)
        {
            await photoContent.DisposeAsync();
            return null;
        }

        photoContent.Position = 0;

        return new ProfilePhoto(photoContent, contentType, File.GetLastWriteTimeUtc(photoContent.SafeFileHandle));
    }

    private static FileStream? TryOpenForReading(string photoFilePath)
    {
        try
        {
            return new FileStream(
                photoFilePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.ReadWrite | FileShare.Delete,
                bufferSize: 81920,
                useAsync: true);
        }
        catch (Exception exception) when (exception is FileNotFoundException or DirectoryNotFoundException)
        {
            return null;
        }
    }

    private static string? DetectImageContentType(ReadOnlySpan<byte> signature)
    {
        if (signature.StartsWith((ReadOnlySpan<byte>)[0xFF, 0xD8, 0xFF]))
        {
            return "image/jpeg";
        }

        if (signature.StartsWith((ReadOnlySpan<byte>)[0x89, 0x50, 0x4E, 0x47]))
        {
            return "image/png";
        }

        return signature.Length == SignatureLength && signature.StartsWith("RIFF"u8) && signature[8..].SequenceEqual("WEBP"u8)
            ? "image/webp"
            : null;
    }
}
