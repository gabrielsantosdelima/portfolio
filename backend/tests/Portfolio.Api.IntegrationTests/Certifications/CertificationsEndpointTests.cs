using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Portfolio.Api.IntegrationTests.Certifications;

public sealed class CertificationsEndpointTests : IAsyncDisposable
{
    private const string CertificationsEndpointPath = "/api/certifications";

    private readonly string dataDirectoryPath = Path.Combine(Path.GetTempPath(), $"certification-endpoint-tests-{Guid.NewGuid():N}");

    private readonly WebApplicationFactory<Program> webApplicationFactory;

    public CertificationsEndpointTests()
    {
        Directory.CreateDirectory(dataDirectoryPath);
        webApplicationFactory = new WebApplicationFactory<Program>().WithWebHostBuilder(webHostBuilder =>
        {
            webHostBuilder.UseSetting("GitHub:Username", "octocat");
            webHostBuilder.UseSetting("Certifications:FilePath", CertificationsFilePath);
        });
    }

    [Fact]
    public async Task GetCertifications_ReturnsNewestFirstInCamelCaseWithVerificationLinks()
    {
        await File.WriteAllTextAsync(CertificationsFilePath, """
            {
              "version": 1,
              "certifications": [
                { "name": "Old", "issuer": "Org", "issuedOn": "2020-01-01", "expiresOn": "2022-01-01",
                  "verificationUrl": "https://verify.example.com/old" },
                { "name": "New", "issuer": "Org", "issuedOn": "2025-01-01", "credentialId": "ID-1",
                  "verificationUrl": "https://verify.example.com/new", "badgeImageUrl": "https://img.example.com/new.png" }
              ]
            }
            """, TestContext.Current.CancellationToken);

        using var certificationsResponse = await RequestCertificationsAsync();
        var certifications = (await certificationsResponse.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken))
            .EnumerateArray().ToArray();

        certificationsResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        certifications.Select(certification => certification.GetProperty("name").GetString()).ShouldBe(["New", "Old"]);
        certifications[0].GetProperty("issuer").GetString().ShouldBe("Org");
        certifications[0].GetProperty("issuedOn").GetString().ShouldBe("2025-01-01");
        certifications[0].GetProperty("credentialId").GetString().ShouldBe("ID-1");
        certifications[0].GetProperty("verificationUrl").GetString().ShouldBe("https://verify.example.com/new");
        certifications[0].GetProperty("badgeImageUrl").GetString().ShouldBe("https://img.example.com/new.png");
        certifications[0].GetProperty("isExpired").GetBoolean().ShouldBeFalse();
        certifications[1].GetProperty("isExpired").GetBoolean().ShouldBeTrue();
    }

    [Fact]
    public async Task GetCertifications_WithShippedDataFile_ReturnsAtLeastOneCertification()
    {
        using var shippedDataFactory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(webHostBuilder => webHostBuilder.UseSetting("GitHub:Username", "octocat"));
        using var httpClient = shippedDataFactory.CreateClient();

        var certifications = await httpClient.GetFromJsonAsync<JsonElement>(CertificationsEndpointPath, TestContext.Current.CancellationToken);

        certifications.GetArrayLength().ShouldBeGreaterThan(0);
    }

    [Theory]
    [InlineData("")]
    [InlineData("?lang=pt")]
    public async Task GetCertifications_WithShippedDataFiles_ReturnsTheThreeRealCertificationsNewestFirst(string languageQuery)
    {
        using var shippedDataFactory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(webHostBuilder => webHostBuilder.UseSetting("GitHub:Username", "octocat"));
        using var httpClient = shippedDataFactory.CreateClient();

        var certifications = (await httpClient.GetFromJsonAsync<JsonElement>($"{CertificationsEndpointPath}{languageQuery}", TestContext.Current.CancellationToken))
            .EnumerateArray().ToArray();

        certifications.Select(certification => certification.GetProperty("name").GetString()).ShouldBe(
        [
            "Cambridge English Proficiency - C1 Level",
            "COBOL Programming Certification",
            "Microservices Certification",
        ]);
        var cambridge = certifications[0];
        cambridge.GetProperty("issuer").GetString().ShouldBe("Exchange Solucoes em Idiomas");
        cambridge.GetProperty("issuedOn").GetString().ShouldBe("2025-09-01");
        cambridge.GetProperty("isIssuedOnYearOnly").GetBoolean().ShouldBeFalse();
        cambridge.GetProperty("credentialId").GetString().ShouldBe("BR45113082003");
        cambridge.GetProperty("verificationUrl").ValueKind.ShouldBe(JsonValueKind.Null);
        certifications.Skip(1).Select(certification => certification.GetProperty("verificationUrl").GetString()).ShouldBe(
        [
            "https://unibb.alura.com.br/certificate/d2fda63a-c517-4b7f-9bd9-bbcc29c74c26",
            "https://unibb.alura.com.br/certificate/50dd9d6e-7dc8-4229-b59c-c2be494fbbc3",
        ]);
        certifications.Skip(1).ShouldAllBe(certification => certification.GetProperty("isIssuedOnYearOnly").GetBoolean());
        certifications.Skip(1).ShouldAllBe(certification => certification.GetProperty("issuer").GetString() == "UniBB & Alura");
    }

    [Fact]
    public async Task GetCertifications_WhenDataFileIsMissing_ReturnsServiceUnavailableProblemDetails()
    {
        using var certificationsResponse = await RequestCertificationsAsync();
        var problemDetails = await certificationsResponse.Content.ReadFromJsonAsync<ProblemDetails>(TestContext.Current.CancellationToken);

        certificationsResponse.StatusCode.ShouldBe(HttpStatusCode.ServiceUnavailable);
        problemDetails!.Extensions["errorCode"]!.ToString().ShouldBe("Certifications.DataUnavailable");
    }

    public async ValueTask DisposeAsync()
    {
        await webApplicationFactory.DisposeAsync();
        Directory.Delete(dataDirectoryPath, recursive: true);
    }

    private string CertificationsFilePath => Path.Combine(dataDirectoryPath, "certifications.json");

    private async Task<HttpResponseMessage> RequestCertificationsAsync()
    {
        using var httpClient = webApplicationFactory.CreateClient();

        return await httpClient.GetAsync(CertificationsEndpointPath, TestContext.Current.CancellationToken);
    }
}
