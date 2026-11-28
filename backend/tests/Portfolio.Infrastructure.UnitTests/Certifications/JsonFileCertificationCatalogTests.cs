using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Portfolio.Domain.Certifications;
using Portfolio.Infrastructure.Certifications;

namespace Portfolio.Infrastructure.UnitTests.Certifications;

public sealed class JsonFileCertificationCatalogTests : IDisposable
{
    private readonly string contentRootPath = Path.Combine(Path.GetTempPath(), $"certification-catalog-tests-{Guid.NewGuid():N}");

    public JsonFileCertificationCatalogTests() => Directory.CreateDirectory(contentRootPath);

    [Fact]
    public async Task ListAllCertificationsAsync_ParsesCertificationsFromRelativeFilePath()
    {
        await WriteCertificationFileAsync("""
            {
              "version": 1,
              "certifications": [
                {
                  "name": " Cloud Fundamentals ",
                  "issuer": "Cloud Org",
                  "issuedOn": "2024-06-01",
                  "expiresOn": "2027-06-01",
                  "credentialId": "ABC-123",
                  "verificationUrl": "https://verify.example.com/abc-123",
                  "badgeImageUrl": "https://img.example.com/badge.png"
                },
                {
                  "name": "Minimal",
                  "issuer": "Org",
                  "issuedOn": "2023-01-15",
                  "verificationUrl": "http://verify.example.com/minimal"
                }
              ]
            }
            """);

        var listResult = await CreateCatalog().ListAllCertificationsAsync(TestContext.Current.CancellationToken);

        var certifications = listResult.Value;
        certifications.Count.ShouldBe(2);
        certifications[0].ShouldBe(new Certification(
            "Cloud Fundamentals",
            "Cloud Org",
            new DateOnly(2024, 6, 1),
            new DateOnly(2027, 6, 1),
            "ABC-123",
            new Uri("https://verify.example.com/abc-123"),
            new Uri("https://img.example.com/badge.png")));
        certifications[1].ExpiresOn.ShouldBeNull();
        certifications[1].CredentialId.ShouldBeNull();
        certifications[1].BadgeImageUrl.ShouldBeNull();
    }

    [Fact]
    public async Task ListAllCertificationsAsync_AcceptsACertificationWithoutVerificationUrlAndReadsYearOnlyFlag()
    {
        await WriteCertificationFileAsync("""
            {
              "certifications": [
                { "name": "No link", "issuer": "Org", "issuedOn": "2025-09-01", "credentialId": "ID-1", "verificationUrl": null },
                { "name": "Blank link", "issuer": "Org", "issuedOn": "2024-01-01", "verificationUrl": "  ", "issuedOnYearOnly": true }
              ]
            }
            """);

        var listResult = await CreateCatalog().ListAllCertificationsAsync(TestContext.Current.CancellationToken);

        var certifications = listResult.Value;
        certifications.Select(certification => certification.VerificationUrl).ShouldBe([null, null]);
        certifications[0].CredentialId.ShouldBe("ID-1");
        certifications.Select(certification => certification.IsIssuedOnYearOnly).ShouldBe([false, true]);
    }

    [Fact]
    public async Task ListAllCertificationsAsync_WhenFileIsMissing_ReturnsUnavailable()
    {
        var listResult = await CreateCatalog().ListAllCertificationsAsync(TestContext.Current.CancellationToken);

        listResult.Error.ShouldBe(CertificationErrors.CertificationDataUnavailable);
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("""{ "certifications": [ { "issuer": "O", "issuedOn": "2024-01-01", "verificationUrl": "https://a.example" } ] }""")]
    [InlineData("""{ "certifications": [ { "name": "N", "issuer": "O", "issuedOn": "2024-01-01", "verificationUrl": "javascript:alert(1)" } ] }""")]
    [InlineData("""{ "certifications": [ { "name": "N", "issuer": "O", "issuedOn": "2024-01-01", "verificationUrl": "/relative/path" } ] }""")]
    [InlineData("""{ "certifications": [ { "name": "N", "issuer": "O", "issuedOn": "2024-01-01", "verificationUrl": "https://a.example", "badgeImageUrl": "ftp://img.example/badge.png" } ] }""")]
    public async Task ListAllCertificationsAsync_WhenFileIsInvalid_ReturnsUnavailable(string invalidFileContent)
    {
        await WriteCertificationFileAsync(invalidFileContent);

        var listResult = await CreateCatalog().ListAllCertificationsAsync(TestContext.Current.CancellationToken);

        listResult.Error.ShouldBe(CertificationErrors.CertificationDataUnavailable);
    }

    public void Dispose() => Directory.Delete(contentRootPath, recursive: true);

    private Task WriteCertificationFileAsync(string fileContent) =>
        File.WriteAllTextAsync(Path.Combine(contentRootPath, "certifications.json"), fileContent, TestContext.Current.CancellationToken);

    private JsonFileCertificationCatalog CreateCatalog()
    {
        var hostEnvironment = Substitute.For<IHostEnvironment>();
        hostEnvironment.ContentRootPath.Returns(contentRootPath);

        return new JsonFileCertificationCatalog(
            Options.Create(new CertificationDataOptions { FilePath = "certifications.json" }),
            hostEnvironment,
            NullLogger<JsonFileCertificationCatalog>.Instance);
    }
}
