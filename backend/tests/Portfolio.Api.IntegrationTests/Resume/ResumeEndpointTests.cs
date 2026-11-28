using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Portfolio.Api.IntegrationTests.Resume;

public sealed class ResumeEndpointTests : IAsyncDisposable
{
    private const string ResumeEndpointPath = "/api/resume";

    private readonly string storageDirectoryPath =
        Path.Combine(Path.GetTempPath(), $"resume-endpoint-tests-{Guid.NewGuid():N}");

    private readonly WebApplicationFactory<Program> webApplicationFactory;

    public ResumeEndpointTests()
    {
        Directory.CreateDirectory(storageDirectoryPath);
        webApplicationFactory = new WebApplicationFactory<Program>().WithWebHostBuilder(webHostBuilder =>
        {
            webHostBuilder.UseSetting("GitHub:Username", "octocat");
            webHostBuilder.UseSetting("Resume:FilePath", ResumeFilePath);
        });
    }

    [Fact]
    public async Task GetResume_StreamsFixturePdfBytes()
    {
        await File.WriteAllBytesAsync(ResumeFilePath, GenerateFixturePdf("first"), TestContext.Current.CancellationToken);

        using var resumeResponse = await RequestResumeAsync();

        resumeResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await resumeResponse.Content.ReadAsByteArrayAsync(TestContext.Current.CancellationToken))
            .ShouldBe(GenerateFixturePdf("first"));
    }

    [Fact]
    public async Task GetResume_RespondsAsPdfAttachmentWithDescriptiveFileName()
    {
        await File.WriteAllBytesAsync(ResumeFilePath, GenerateFixturePdf("first"), TestContext.Current.CancellationToken);

        using var resumeResponse = await RequestResumeAsync();

        resumeResponse.Content.Headers.ContentType?.MediaType.ShouldBe("application/pdf");
        resumeResponse.Content.Headers.ContentDisposition?.DispositionType.ShouldBe("attachment");
        resumeResponse.Content.Headers.ContentDisposition?.FileName.ShouldBe("Gabriel-Lima-Resume.pdf");
    }

    [Fact]
    public async Task GetResume_AfterReplacingFile_ServesNewContentWithoutRestart()
    {
        await File.WriteAllBytesAsync(ResumeFilePath, GenerateFixturePdf("first"), TestContext.Current.CancellationToken);
        using var firstResponse = await RequestResumeAsync();
        await firstResponse.Content.ReadAsByteArrayAsync(TestContext.Current.CancellationToken);

        await File.WriteAllBytesAsync(ResumeFilePath, GenerateFixturePdf("second"), TestContext.Current.CancellationToken);
        using var secondResponse = await RequestResumeAsync();

        (await secondResponse.Content.ReadAsByteArrayAsync(TestContext.Current.CancellationToken))
            .ShouldBe(GenerateFixturePdf("second"));
    }

    [Fact]
    public async Task GetResume_WhenFileIsMissing_RespondsWithFriendlyNotFoundProblem()
    {
        using var resumeResponse = await RequestResumeAsync();
        var problemDocument = await resumeResponse.Content
            .ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);

        resumeResponse.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        resumeResponse.Content.Headers.ContentType?.MediaType.ShouldBe("application/problem+json");
        problemDocument.GetProperty("status").GetInt32().ShouldBe(404);
        problemDocument.GetProperty("errorCode").GetString().ShouldBe("Resume.NotFound");
        problemDocument.GetProperty("detail").GetString().ShouldNotBeNullOrWhiteSpace();
    }

    public async ValueTask DisposeAsync()
    {
        await webApplicationFactory.DisposeAsync();
        Directory.Delete(storageDirectoryPath, recursive: true);
    }

    private string ResumeFilePath => Path.Combine(storageDirectoryPath, "resume.pdf");

    private static byte[] GenerateFixturePdf(string marker) =>
        Encoding.ASCII.GetBytes($"%PDF-1.4\n1 0 obj\n<< /Type /Catalog >>\nendobj\n%{marker}\ntrailer\n<< /Root 1 0 R >>\n%%EOF\n");

    private async Task<HttpResponseMessage> RequestResumeAsync()
    {
        using var httpClient = webApplicationFactory.CreateClient();

        return await httpClient.GetAsync(ResumeEndpointPath, TestContext.Current.CancellationToken);
    }
}
