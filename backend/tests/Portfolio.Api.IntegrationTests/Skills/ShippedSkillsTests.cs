using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Portfolio.Api.IntegrationTests.Skills;

public sealed class ShippedSkillsTests : IAsyncDisposable
{
    private readonly WebApplicationFactory<Program> webApplicationFactory = new WebApplicationFactory<Program>()
        .WithWebHostBuilder(webHostBuilder => webHostBuilder
            .UseSetting("GitHub:Username", "octocat")
            .UseSetting("Resume:FilePath", Path.Combine(Path.GetTempPath(), $"missing-resume-{Guid.NewGuid():N}.pdf")));

    [Fact]
    public async Task GetSkills_ShippedSkillsHaveNoDuplicateNamesOrIconIdentifiers()
    {
        var shippedSkills = await ReadShippedSkillsAsync();

        shippedSkills.Select(skill => skill.Name).ShouldBeUnique(StringComparer.OrdinalIgnoreCase);
        shippedSkills.Select(skill => skill.IconIdentifier).ShouldBeUnique(StringComparer.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("C#")]
    [InlineData("MassTransit")]
    [InlineData("RabbitMQ")]
    [InlineData("Domain-Driven Design")]
    [InlineData("CQRS")]
    [InlineData("Outbox Pattern")]
    [InlineData("COBOL")]
    [InlineData("JCL")]
    [InlineData("DB2")]
    [InlineData("Oracle")]
    [InlineData("MongoDB")]
    [InlineData("AWS")]
    [InlineData("Azure DevOps")]
    [InlineData("OpenTelemetry")]
    [InlineData("Scrum")]
    [InlineData("Kanban")]
    [InlineData("AI-Assisted Development")]
    [InlineData("Spec-Driven Development")]
    [InlineData("AI Agents")]
    [InlineData("Subagents")]
    public async Task GetSkills_ShippedSkillsIncludeTheResumeSkill(string resumeSkillName)
    {
        var shippedSkills = await ReadShippedSkillsAsync();

        shippedSkills.Select(skill => skill.Name).ShouldContain(resumeSkillName);
    }

    [Fact]
    public async Task GetSkills_ShippedBackendSkillsAreSplitIntoSubcategories()
    {
        using var httpClient = webApplicationFactory.CreateClient();
        var skillCategories = await httpClient.GetFromJsonAsync<JsonElement>("/api/skills", TestContext.Current.CancellationToken);
        var backendCategory = skillCategories.EnumerateArray()
            .Single(skillCategory => skillCategory.GetProperty("category").GetString() == "Backend");

        var subcategories = backendCategory.GetProperty("skills").EnumerateArray()
            .Select(skill => skill.GetProperty("subcategory").GetString())
            .ToList();

        subcategories.Distinct().ShouldBe([".NET", "Architecture", "Messaging", "Mainframe"]);
    }

    public async ValueTask DisposeAsync() => await webApplicationFactory.DisposeAsync();

    private async Task<IReadOnlyList<(string Name, string IconIdentifier)>> ReadShippedSkillsAsync()
    {
        using var httpClient = webApplicationFactory.CreateClient();
        var skillCategories = await httpClient.GetFromJsonAsync<JsonElement>("/api/skills", TestContext.Current.CancellationToken);

        return
        [
            .. skillCategories.EnumerateArray()
                .SelectMany(skillCategory => skillCategory.GetProperty("skills").EnumerateArray())
                .Select(skill => (skill.GetProperty("name").GetString()!, skill.GetProperty("iconIdentifier").GetString()!)),
        ];
    }
}
