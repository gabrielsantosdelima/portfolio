using Microsoft.AspNetCore.Http.HttpResults;
using Portfolio.Api.Http;
using Portfolio.Application.Skills;

namespace Portfolio.Api.Endpoints;

public static class SkillEndpoints
{
    public const string SkillsRoutePrefix = "/api/skills";

    public static IEndpointRouteBuilder MapSkillEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var skillsGroup = endpoints.MapGroup(SkillsRoutePrefix).WithTags("Skills");

        skillsGroup.MapGet(string.Empty, ListSkillsGroupedByCategory)
            .WithName("ListSkillsGroupedByCategory")
            .WithSummary("Lists the configured skills grouped by category, in configured order.");

        skillsGroup.MapGet("languages", ListLanguageUsageAsync)
            .WithName("ListLanguageUsage")
            .WithSummary("Lists language usage percentages aggregated across the portfolio repositories, largest first.");

        return endpoints;
    }

    private static async Task<Results<Ok<IReadOnlyList<LanguageUsageDto>>, ProblemHttpResult>> ListLanguageUsageAsync(
        ListLanguageUsageUseCase listLanguageUsageUseCase,
        CancellationToken cancellationToken)
    {
        var listLanguageUsageResult = await listLanguageUsageUseCase.ExecuteAsync(cancellationToken);

        return listLanguageUsageResult.Match<Results<Ok<IReadOnlyList<LanguageUsageDto>>, ProblemHttpResult>>(
            languageUsage => TypedResults.Ok(languageUsage),
            failureError => failureError.ToProblemHttpResult());
    }

    private static Results<Ok<IReadOnlyList<SkillCategoryDto>>, ProblemHttpResult> ListSkillsGroupedByCategory(
        ListSkillsGroupedByCategoryUseCase listSkillsGroupedByCategoryUseCase)
    {
        var listSkillsResult = listSkillsGroupedByCategoryUseCase.Execute();

        return listSkillsResult.Match<Results<Ok<IReadOnlyList<SkillCategoryDto>>, ProblemHttpResult>>(
            skillCategories => TypedResults.Ok(skillCategories),
            failureError => failureError.ToProblemHttpResult());
    }
}
