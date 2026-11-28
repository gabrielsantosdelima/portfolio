using Microsoft.Extensions.DependencyInjection;
using Portfolio.Application.Projects;
using Portfolio.Application.Skills;

namespace Portfolio.Application;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationUseCases(this IServiceCollection services)
    {
        services.AddTransient<ListPortfolioProjectsUseCase>();
        services.AddTransient<ListSkillsGroupedByCategoryUseCase>();

        return services;
    }
}
