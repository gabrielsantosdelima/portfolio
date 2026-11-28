using Microsoft.Extensions.Time.Testing;
using Portfolio.Application.Certifications;
using Portfolio.Application.Common;
using Portfolio.Domain.Certifications;

namespace Portfolio.Application.UnitTests.Certifications;

public sealed class ListCertificationsUseCaseTests
{
    private readonly ICertificationCatalog certificationCatalog = Substitute.For<ICertificationCatalog>();
    private readonly FakeTimeProvider fakeTimeProvider = new(new DateTimeOffset(2026, 11, 28, 9, 0, 0, TimeSpan.Zero));

    [Fact]
    public async Task ExecuteAsync_OrdersNewestIssuedFirst()
    {
        GivenCertifications(
            CreateCertification("older", new DateOnly(2021, 1, 1)),
            CreateCertification("newest", new DateOnly(2025, 1, 1)),
            CreateCertification("middle", new DateOnly(2023, 1, 1)));

        var listResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listResult.Value.Select(certification => certification.Name).ShouldBe(["newest", "middle", "older"]);
    }

    [Fact]
    public async Task ExecuteAsync_FlagsOnlyCertificationsPastTheirExpiryAsExpired()
    {
        GivenCertifications(
            CreateCertification("no-expiry", new DateOnly(2024, 1, 1)),
            CreateCertification("valid", new DateOnly(2024, 1, 1), new DateOnly(2027, 1, 1)),
            CreateCertification("expired", new DateOnly(2020, 1, 1), new DateOnly(2023, 1, 1)));

        var listResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listResult.Value.ToDictionary(certification => certification.Name, certification => certification.IsExpired)
            .ShouldBe(new Dictionary<string, bool> { ["no-expiry"] = false, ["valid"] = false, ["expired"] = true });
    }

    [Fact]
    public async Task ExecuteAsync_ExposesVerificationUrlAndCredentialId()
    {
        GivenCertifications(CreateCertification("cert", new DateOnly(2024, 1, 1)));

        var listResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        var certification = listResult.Value.ShouldHaveSingleItem();
        certification.VerificationUrl.ShouldBe(new Uri("https://example.com/verify/cert"));
        certification.CredentialId.ShouldBe("ID-cert");
    }

    [Fact]
    public async Task ExecuteAsync_WhenCatalogFails_ReturnsSameFailure()
    {
        certificationCatalog.ListAllCertificationsAsync(Arg.Any<CancellationToken>())
            .Returns(Result<IReadOnlyList<Certification>>.Failure(CertificationErrors.CertificationDataUnavailable));

        var listResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listResult.Error.ShouldBe(CertificationErrors.CertificationDataUnavailable);
    }

    private ListCertificationsUseCase CreateUseCase() => new(certificationCatalog, fakeTimeProvider);

    private void GivenCertifications(params Certification[] certifications) =>
        certificationCatalog.ListAllCertificationsAsync(Arg.Any<CancellationToken>())
            .Returns(Result<IReadOnlyList<Certification>>.Success(certifications));

    private static Certification CreateCertification(string name, DateOnly issuedOn, DateOnly? expiresOn = null) => new(
        name,
        "Issuer",
        issuedOn,
        expiresOn,
        $"ID-{name}",
        new Uri($"https://example.com/verify/{name}"),
        null);
}
