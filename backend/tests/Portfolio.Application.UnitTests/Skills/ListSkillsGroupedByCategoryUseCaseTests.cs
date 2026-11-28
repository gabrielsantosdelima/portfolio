using Portfolio.Application.Skills;
using Portfolio.Domain.Skills;

namespace Portfolio.Application.UnitTests.Skills;

public sealed class ListSkillsGroupedByCategoryUseCaseTests
{
    private readonly ISkillCatalog skillCatalog = Substitute.For<ISkillCatalog>();

    [Fact]
    public void Execute_GroupsSkillsByCategoryPreservingCatalogOrder()
    {
        GivenCatalogContains(
            new Skill("C#", "Backend", "csharp"),
            new Skill("Angular", "Frontend", "angular"),
            new Skill(".NET", "Backend", "dotnet"));

        var listSkillsResult = CreateUseCase().Execute();

        listSkillsResult.IsSuccess.ShouldBeTrue();
        listSkillsResult.Value.Select(skillCategory => skillCategory.Category).ShouldBe(["Backend", "Frontend"]);
        listSkillsResult.Value[0].Skills.Select(skill => skill.Name).ShouldBe(["C#", ".NET"]);
        listSkillsResult.Value[1].Skills.Select(skill => skill.Name).ShouldBe(["Angular"]);
    }

    [Fact]
    public void Execute_MapsSkillNameAndIconIdentifier()
    {
        GivenCatalogContains(new Skill("Docker", "DevOps", "docker"));

        var listSkillsResult = CreateUseCase().Execute();

        var devOpsCategory = listSkillsResult.Value.ShouldHaveSingleItem();
        devOpsCategory.Category.ShouldBe("DevOps");
        devOpsCategory.Skills.ShouldHaveSingleItem().ShouldBe(new SkillDto("Docker", "docker"));
    }

    [Fact]
    public void Execute_TreatsCategoryNamesCaseInsensitively()
    {
        GivenCatalogContains(
            new Skill("C#", "Backend", "csharp"),
            new Skill(".NET", "backend", "dotnet"));

        var listSkillsResult = CreateUseCase().Execute();

        listSkillsResult.Value.ShouldHaveSingleItem().Skills.Count.ShouldBe(2);
    }

    [Fact]
    public void Execute_WhenCatalogIsEmpty_ReturnsEmptyList()
    {
        GivenCatalogContains();

        var listSkillsResult = CreateUseCase().Execute();

        listSkillsResult.IsSuccess.ShouldBeTrue();
        listSkillsResult.Value.ShouldBeEmpty();
    }

    private ListSkillsGroupedByCategoryUseCase CreateUseCase() => new(skillCatalog);

    private void GivenCatalogContains(params Skill[] skills) => skillCatalog.ListAllSkills().Returns(skills);
}
