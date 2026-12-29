using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Portfolio.Api.IntegrationTests.About;

public sealed class ProfilePhotoEndpointTests : IAsyncDisposable
{
    private const string PhotoEndpointPath = "/api/about/photo";
    private const string BundledPhotoPath = "/images/gabriel-lima-portrait.jpg";

    private static readonly byte[] JpegBytes = [0xFF, 0xD8, 0xFF, 0xE0, 1, 2, 3, 4, 5, 6, 7, 8, 9];
    private static readonly byte[] PngBytes = [0x89, 0x50, 0x4E, 0x47, 1, 2, 3, 4, 5, 6, 7, 8, 9];

    private readonly string storageDirectoryPath =
        Path.Combine(Path.GetTempPath(), $"profile-photo-tests-{Guid.NewGuid():N}");

    private readonly WebApplicationFactory<Program> webApplicationFactory;

    public ProfilePhotoEndpointTests()
    {
        Directory.CreateDirectory(storageDirectoryPath);
        webApplicationFactory = new WebApplicationFactory<Program>().WithWebHostBuilder(webHostBuilder =>
        {
            webHostBuilder.UseSetting("GitHub:Username", "octocat");
            webHostBuilder.UseSetting("Photo:FilePath", PhotoFilePath);
        });
    }

    [Fact]
    public async Task GetAbout_WithoutUploadedPhoto_KeepsTheBundledPortrait()
    {
        using var httpClient = webApplicationFactory.CreateClient();

        var photoPath = await ReadPhotoPathAsync(httpClient);
        using var photoResponse = await httpClient.GetAsync(PhotoEndpointPath, TestContext.Current.CancellationToken);

        photoPath.ShouldBe(BundledPhotoPath);
        photoResponse.StatusCode.ShouldBe(HttpStatusCode.NotFound);
    }

    [Theory]
    [InlineData("image/jpeg")]
    [InlineData("image/png")]
    public async Task GetAbout_WithUploadedPhoto_PointsToItAndServesItWithItsContentType(string contentType)
    {
        var photoBytes = contentType == "image/png" ? PngBytes : JpegBytes;
        await File.WriteAllBytesAsync(PhotoFilePath, photoBytes, TestContext.Current.CancellationToken);
        using var httpClient = webApplicationFactory.CreateClient();

        var photoPath = await ReadPhotoPathAsync(httpClient);
        using var photoResponse = await httpClient.GetAsync(photoPath, TestContext.Current.CancellationToken);

        photoPath.ShouldStartWith($"{PhotoEndpointPath}?v=");
        photoResponse.Content.Headers.ContentType?.MediaType.ShouldBe(contentType);
        (await photoResponse.Content.ReadAsByteArrayAsync(TestContext.Current.CancellationToken)).ShouldBe(photoBytes);
    }

    [Fact]
    public async Task GetAbout_AfterThePhotoIsReplaced_ChangesThePhotoAddress()
    {
        using var httpClient = webApplicationFactory.CreateClient();
        await File.WriteAllBytesAsync(PhotoFilePath, JpegBytes, TestContext.Current.CancellationToken);
        var firstPhotoPath = await ReadPhotoPathAsync(httpClient);

        await File.WriteAllBytesAsync(PhotoFilePath, PngBytes, TestContext.Current.CancellationToken);
        File.SetLastWriteTimeUtc(PhotoFilePath, DateTime.UtcNow.AddMinutes(1));
        var secondPhotoPath = await ReadPhotoPathAsync(httpClient);

        secondPhotoPath.ShouldNotBe(firstPhotoPath);
    }

    [Fact]
    public async Task GetAbout_WhenTheUploadedFileIsNotAnImage_KeepsTheBundledPortrait()
    {
        await File.WriteAllTextAsync(PhotoFilePath, "<svg></svg>", TestContext.Current.CancellationToken);
        using var httpClient = webApplicationFactory.CreateClient();

        var photoPath = await ReadPhotoPathAsync(httpClient);

        photoPath.ShouldBe(BundledPhotoPath);
    }

    public async ValueTask DisposeAsync()
    {
        await webApplicationFactory.DisposeAsync();
        Directory.Delete(storageDirectoryPath, recursive: true);
    }

    private string PhotoFilePath => Path.Combine(storageDirectoryPath, "portrait.jpg");

    private static async Task<string> ReadPhotoPathAsync(HttpClient httpClient)
    {
        var profile = await httpClient.GetFromJsonAsync<JsonElement>("/api/about", TestContext.Current.CancellationToken);

        return profile.GetProperty("photoPath").GetString()!;
    }
}
