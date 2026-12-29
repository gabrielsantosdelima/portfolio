using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;

namespace Portfolio.Api.IntegrationTests.Skills;

public sealed class SkillsEndpointTests : IAsyncDisposable
{
    private const string SkillsEndpointPath = "/api/skills";

    private readonly WebApplicationFactory<Program> webApplicationFactory = new WebApplicationFactory<Program>()
        .WithWebHostBuilder(webHostBuilder => webHostBuilder
            .UseSetting("GitHub:Username", "octocat")
            .UseSetting("Resume:FilePath", Path.Combine(Path.GetTempPath(), $"missing-resume-{Guid.NewGuid():N}.pdf")));

    [Fact]
    public async Task GetSkills_ReturnsConfiguredSkillsGroupedByCategory()
    {
        using var skillsResponse = await RequestSkillsAsync(webApplicationFactory);
        var skillCategories = await ReadJsonArrayAsync(skillsResponse);

        skillsResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        var categoryNames = skillCategories.Select(skillCategory => skillCategory.GetProperty("category").GetString());
        categoryNames.ShouldBe(["Backend", "Frontend", "Database", "DevOps", "Testing", "AI"]);
    }

    [Fact]
    public async Task GetSkills_ExposesNameAndIconIdentifierInCamelCase()
    {
        using var skillsResponse = await RequestSkillsAsync(webApplicationFactory);
        var backendCategory = (await ReadJsonArrayAsync(skillsResponse)).First();

        var firstSkill = backendCategory.GetProperty("skills").EnumerateArray().First();
        firstSkill.GetProperty("name").GetString().ShouldBe("C#");
        firstSkill.GetProperty("iconIdentifier").GetString().ShouldBe("csharp");
    }

    [Fact]
    public async Task GetSkills_GroupsSkillsFromOverriddenConfiguration()
    {
        using var overriddenFactory = webApplicationFactory.WithWebHostBuilder(webHostBuilder =>
            webHostBuilder.ConfigureAppConfiguration((_, configurationBuilder) =>
                configurationBuilder.AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Skills:Items:0:Name"] = "Terraform",
                    ["Skills:Items:0:Category"] = "Infrastructure",
                    ["Skills:Items:0:IconIdentifier"] = "terraform",
                    ["Skills:Items:1:Name"] = "Docker",
                    ["Skills:Items:1:Category"] = "Infrastructure",
                    ["Skills:Items:1:IconIdentifier"] = "docker",
                })));

        using var skillsResponse = await RequestSkillsAsync(overriddenFactory);
        var skillCategories = await ReadJsonArrayAsync(skillsResponse);

        var infrastructureCategory = skillCategories.Single(skillCategory =>
            skillCategory.GetProperty("category").GetString() == "Infrastructure");
        infrastructureCategory.GetProperty("skills").EnumerateArray()
            .Select(skill => skill.GetProperty("name").GetString())
            .ShouldBe(["Terraform", "Docker"]);
    }

    public async ValueTask DisposeAsync() => await webApplicationFactory.DisposeAsync();

    private static async Task<HttpResponseMessage> RequestSkillsAsync(WebApplicationFactory<Program> factory)
    {
        using var httpClient = factory.CreateClient();

        return await httpClient.GetAsync(SkillsEndpointPath, TestContext.Current.CancellationToken);
    }

    private static async Task<IReadOnlyList<JsonElement>> ReadJsonArrayAsync(HttpResponseMessage skillsResponse)
    {
        var skillsDocument = await skillsResponse.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);

        return [.. skillsDocument.EnumerateArray()];
    }
}
