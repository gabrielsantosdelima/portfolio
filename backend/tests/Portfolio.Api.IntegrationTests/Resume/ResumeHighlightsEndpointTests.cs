using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using UglyToad.PdfPig.Content;
using UglyToad.PdfPig.Core;
using UglyToad.PdfPig.Fonts.Standard14Fonts;
using UglyToad.PdfPig.Writer;

namespace Portfolio.Api.IntegrationTests.Resume;

public sealed class ResumeHighlightsEndpointTests : IAsyncDisposable
{
    private const string ResumeHighlightsEndpointPath = "/api/resume/highlights";

    private readonly string storageDirectoryPath =
        Path.Combine(Path.GetTempPath(), $"resume-highlights-tests-{Guid.NewGuid():N}");

    private readonly WebApplicationFactory<Program> webApplicationFactory;

    public ResumeHighlightsEndpointTests()
    {
        Directory.CreateDirectory(storageDirectoryPath);
        webApplicationFactory = new WebApplicationFactory<Program>().WithWebHostBuilder(webHostBuilder =>
        {
            webHostBuilder.UseSetting("GitHub:Username", "octocat");
            webHostBuilder.UseSetting("Resume:FilePath", ResumeFilePath);
        });
    }

    [Fact]
    public async Task GetResumeHighlights_ReturnsTheResultsWrittenInTheResume()
    {
        await File.WriteAllBytesAsync(
            ResumeFilePath,
            BuildPdf(
                "Experience",
                "Acme | Remote May 2026 - Present",
                "• Reduced response time from 400ms to 100ms",
                "Globex | Remote May 2024 - April 2026",
                "• Ran credit card flows at 5 million transactions a day"),
            TestContext.Current.CancellationToken);
        using var httpClient = webApplicationFactory.CreateClient();

        var highlights = await httpClient.GetFromJsonAsync<JsonElement>(
            ResumeHighlightsEndpointPath, TestContext.Current.CancellationToken);

        var volumeHighlight = highlights.GetProperty("volumeHighlight");
        volumeHighlight.GetProperty("organization").GetString().ShouldBe("Globex");
        volumeHighlight.GetProperty("millionsOfDailyTransactions").GetInt32().ShouldBe(5);
        volumeHighlight.GetProperty("statements").GetArrayLength().ShouldBe(1);
        var improvement = highlights.GetProperty("improvementHighlights").EnumerateArray().ShouldHaveSingleItem();
        improvement.GetProperty("organization").GetString().ShouldBe("Acme");
        improvement.GetProperty("improvementPercentage").GetInt32().ShouldBe(75);
        improvement.GetProperty("beforeMilliseconds").GetInt32().ShouldBe(400);
        improvement.GetProperty("afterMilliseconds").GetInt32().ShouldBe(100);
    }

    [Fact]
    public async Task GetResumeHighlights_WhenFileIsMissing_RespondsWithNotFoundProblem()
    {
        using var httpClient = webApplicationFactory.CreateClient();

        using var highlightsResponse = await httpClient.GetAsync(
            ResumeHighlightsEndpointPath, TestContext.Current.CancellationToken);

        highlightsResponse.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        highlightsResponse.Content.Headers.ContentType?.MediaType.ShouldBe("application/problem+json");
    }

    [Fact]
    public async Task GetEmployerSkills_ReturnsTheShippedSkillsMentionedUnderEachEmployer()
    {
        await File.WriteAllBytesAsync(
            ResumeFilePath,
            BuildPdf("Experience", "Acme | Remote May 2026 - Present", "Skills: C#, Docker."),
            TestContext.Current.CancellationToken);
        using var httpClient = webApplicationFactory.CreateClient();

        var employers = await httpClient.GetFromJsonAsync<JsonElement>(
            "/api/resume/employer-skills", TestContext.Current.CancellationToken);

        var employer = employers.EnumerateArray().ShouldHaveSingleItem();
        employer.GetProperty("organization").GetString().ShouldBe("Acme");
        employer.GetProperty("skillNames").EnumerateArray().Select(skillName => skillName.GetString())
            .ShouldBe(["C#", "Docker"]);
    }

    [Fact]
    public async Task GetSkills_FollowsTheSkillsWrittenInTheCurrentResume()
    {
        using var httpClient = webApplicationFactory.CreateClient();
        await File.WriteAllBytesAsync(
            ResumeFilePath, BuildPdf("Skills", "Messaging: RabbitMQ"), TestContext.Current.CancellationToken);
        var skillsBeforeUpdate = await ReadSkillNamesAsync(httpClient);

        await File.WriteAllBytesAsync(
            ResumeFilePath, BuildPdf("Skills", "Messaging: RabbitMQ | Apache Kafka"), TestContext.Current.CancellationToken);
        var skillsAfterUpdate = await ReadSkillNamesAsync(httpClient);

        skillsBeforeUpdate.ShouldBe(["RabbitMQ"]);
        skillsAfterUpdate.ShouldBe(["RabbitMQ", "Apache Kafka"]);
    }

    private static async Task<IReadOnlyList<string?>> ReadSkillNamesAsync(HttpClient httpClient)
    {
        var skillCategories = await httpClient.GetFromJsonAsync<JsonElement>(
            "/api/skills", TestContext.Current.CancellationToken);

        return
        [
            .. skillCategories.EnumerateArray()
                .SelectMany(skillCategory => skillCategory.GetProperty("skills").EnumerateArray())
                .Select(skill => skill.GetProperty("name").GetString()),
        ];
    }

    public async ValueTask DisposeAsync()
    {
        await webApplicationFactory.DisposeAsync();
        Directory.Delete(storageDirectoryPath, recursive: true);
    }

    private string ResumeFilePath => Path.Combine(storageDirectoryPath, "resume.pdf");

    private static byte[] BuildPdf(params string[] lines)
    {
        var documentBuilder = new PdfDocumentBuilder();
        var font = documentBuilder.AddStandard14Font(Standard14Font.Helvetica);
        var page = documentBuilder.AddPage(PageSize.A4);

        for (var lineIndex = 0; lineIndex < lines.Length; lineIndex++)
        {
            page.AddText(lines[lineIndex], 12, new PdfPoint(50, 780 - (lineIndex * 20)), font);
        }

        return documentBuilder.Build();
    }
}
