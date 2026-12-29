using Portfolio.Application.Resume;
using Portfolio.Application.Skills;
using Portfolio.Domain.Skills;

namespace Portfolio.Application.UnitTests.Skills;

public sealed class ListSkillsGroupedByCategoryUseCaseTests
{
    private readonly ISkillCatalog skillCatalog = Substitute.For<ISkillCatalog>();
    private readonly IResumeTextReader resumeTextReader = Substitute.For<IResumeTextReader>();

    [Fact]
    public async Task Execute_GroupsSkillsByCategoryPreservingCatalogOrder()
    {
        GivenCatalogContains(
            new Skill("C#", "Backend", "csharp"),
            new Skill("Angular", "Frontend", "angular"),
            new Skill(".NET", "Backend", "dotnet"));

        var listSkillsResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listSkillsResult.IsSuccess.ShouldBeTrue();
        listSkillsResult.Value.Select(skillCategory => skillCategory.Category).ShouldBe(["Backend", "Frontend"]);
        listSkillsResult.Value[0].Skills.Select(skill => skill.Name).ShouldBe(["C#", ".NET"]);
        listSkillsResult.Value[1].Skills.Select(skill => skill.Name).ShouldBe(["Angular"]);
    }

    [Fact]
    public async Task Execute_MapsSkillNameAndIconIdentifier()
    {
        GivenCatalogContains(new Skill("Docker", "DevOps", "docker"));

        var listSkillsResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        var devOpsCategory = listSkillsResult.Value.ShouldHaveSingleItem();
        devOpsCategory.Category.ShouldBe("DevOps");
        devOpsCategory.Skills.ShouldHaveSingleItem().ShouldBe(new SkillDto("Docker", "docker"));
    }

    [Fact]
    public async Task Execute_MapsSkillSubcategory()
    {
        GivenCatalogContains(new Skill("COBOL", "Backend", "cobol", "Mainframe"));

        var listSkillsResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listSkillsResult.Value.ShouldHaveSingleItem().Skills.ShouldHaveSingleItem().Subcategory.ShouldBe("Mainframe");
    }

    [Fact]
    public async Task Execute_TreatsCategoryNamesCaseInsensitively()
    {
        GivenCatalogContains(
            new Skill("C#", "Backend", "csharp"),
            new Skill(".NET", "backend", "dotnet"));

        var listSkillsResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listSkillsResult.Value.ShouldHaveSingleItem().Skills.Count.ShouldBe(2);
    }

    [Fact]
    public async Task Execute_WhenCatalogIsEmpty_ReturnsEmptyList()
    {
        GivenCatalogContains();

        var listSkillsResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listSkillsResult.IsSuccess.ShouldBeTrue();
        listSkillsResult.Value.ShouldBeEmpty();
    }

    [Fact]
    public async Task Execute_WhenResumeListsSkills_ShowsOnlyWhatTheResumeMentions()
    {
        GivenCatalogContains(
            new Skill("C#", "Backend", "csharp", ".NET"),
            new Skill(".NET", "Backend", "dotnet", ".NET"),
            new Skill("JCL", "Backend", "jcl", "Mainframe"),
            new Skill("Domain-Driven Design", "Backend", "ddd", "Architecture"),
            new Skill("Playwright", "Testing", "playwright"),
            new Skill("OpenTelemetry", "DevOps", "opentelemetry"));
        GivenResume(
            """
            Experience
            Acme | Remote May 2026 – Present
            Skills: JCL.
            Skills
            Languages: C# | .NET 3.1 / 8 / 10
            Architecture: Domain-Driven
            Design (DDD)
            Quality: Observability (OpenTelemetry, Application Insights)
            """);

        var listSkillsResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listSkillsResult.Value.SelectMany(category => category.Skills).Select(skill => skill.Name)
            .ShouldBe(["C#", ".NET", "JCL", "Domain-Driven Design", "OpenTelemetry", "Observability"], ignoreOrder: true);
    }

    [Fact]
    public async Task Execute_PlacesASkillNewToTheCatalogNextToMostOfItsResumeNeighbours()
    {
        GivenCatalogContains(
            new Skill("RabbitMQ", "Backend", "rabbitmq", "Messaging"),
            new Skill("MassTransit", "Backend", "masstransit", "Messaging"));
        GivenResume(
            """
            Skills
            Messaging: RabbitMQ | MassTransit |
            Apache Kafka
            """);

        var listSkillsResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        var backendCategory = listSkillsResult.Value.ShouldHaveSingleItem();
        backendCategory.Skills.ShouldContain(new SkillDto("Apache Kafka", "apachekafka", "Messaging"));
    }

    [Fact]
    public async Task Execute_WhenNeighboursDisagree_ListsTheNewSkillUnderTheResumeHeading()
    {
        GivenCatalogContains(
            new Skill("C#", "Backend", "csharp", ".NET"),
            new Skill("Angular", "Frontend", "angular"));
        GivenResume(
            """
            Skills
            Languages & Frameworks: C# | Angular | Python
            Education
            Elixir: none
            """);

        var listSkillsResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listSkillsResult.Value.Select(category => category.Category)
            .ShouldBe(["Backend", "Frontend", "Languages & Frameworks"]);
        listSkillsResult.Value[2].Skills.ShouldHaveSingleItem().Name.ShouldBe("Python");
    }

    [Theory]
    [InlineData("")]
    [InlineData("Summary\nNo skills section here.")]
    public async Task Execute_WhenResumeHasNoSkillsSection_ShowsTheWholeCatalog(string resumeText)
    {
        GivenCatalogContains(new Skill("Docker", "DevOps", "docker"));
        GivenResume(resumeText);

        var listSkillsResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listSkillsResult.Value.ShouldHaveSingleItem().Skills.ShouldHaveSingleItem().Name.ShouldBe("Docker");
    }

    private ListSkillsGroupedByCategoryUseCase CreateUseCase() => new(skillCatalog, resumeTextReader);

    private void GivenResume(string resumeText) =>
        resumeTextReader.ReadCurrentResumeTextAsync(Arg.Any<CancellationToken>()).Returns(resumeText);

    private void GivenCatalogContains(params Skill[] skills) => skillCatalog.ListAllSkills().Returns(skills);
}
