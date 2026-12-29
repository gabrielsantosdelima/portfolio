using Portfolio.Application.Resume;
using Portfolio.Application.Skills;
using Portfolio.Domain.Resume;
using Portfolio.Domain.Skills;

namespace Portfolio.Application.UnitTests.Resume;

public sealed class ListEmployerSkillsUseCaseTests
{
    private const string ResumeText = """
        Summary
        Kubernetes is only mentioned here.
        Experience
        Acme Corp | Lisbon, Portugal          May 2026 – Present
        • Built ASP.NET Core services on GitHub applying DDD with an
        event-driven flow.
        Skills: C#, Azure (App Service,
        Service Bus).
        Globex | Remote          June 2024 – April 2026
        Skills: .NET 8, COBOL/DB2.
        Initech | Remote          March 2022 – May 2024
        • Nothing from the catalog.
        Education
        Docker course.
        """;

    private static readonly string[] CatalogSkillNames =
    [
        "C#", ".NET", "ASP.NET Core", "Git", "Domain-Driven Design", "Event-Driven Architecture",
        "Azure Service Bus", "COBOL", "DB2", "Docker", "Kubernetes",
    ];

    private readonly IResumeTextReader resumeTextReader = Substitute.For<IResumeTextReader>();
    private readonly ISkillCatalog skillCatalog = Substitute.For<ISkillCatalog>();

    public ListEmployerSkillsUseCaseTests() =>
        skillCatalog.ListAllSkills()
            .Returns([.. CatalogSkillNames.Select(skillName => new Skill(skillName, "Any", "any"))]);

    [Fact]
    public async Task ExecuteAsync_ListsTheCatalogSkillsWrittenUnderEachEmployer()
    {
        GivenResumeText(ResumeText);

        var employerSkillsResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        var employers = employerSkillsResult.Value;
        employers.Select(employer => employer.Organization).ShouldBe(["Acme Corp", "Globex"]);
        employers[0].SkillNames.ShouldBe(
            ["C#", "ASP.NET Core", "Domain-Driven Design", "Event-Driven Architecture", "Azure Service Bus"]);
        employers[1].SkillNames.ShouldBe([".NET", "COBOL", "DB2"]);
    }

    [Fact]
    public async Task ExecuteAsync_WhenResumeIsMissing_ReturnsNotFoundFailure()
    {
        GivenResumeText(null);

        var employerSkillsResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        employerSkillsResult.Error.ShouldBe(ResumeErrors.ResumeNotFound);
    }

    private void GivenResumeText(string? resumeText) =>
        resumeTextReader.ReadCurrentResumeTextAsync(Arg.Any<CancellationToken>()).Returns(resumeText);

    private ListEmployerSkillsUseCase CreateUseCase() => new(resumeTextReader, skillCatalog);
}
