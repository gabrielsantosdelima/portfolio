using Microsoft.Extensions.DependencyInjection;
using Portfolio.Application.Projects;

namespace Portfolio.Application;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationUseCases(this IServiceCollection services)
    {
        services.AddTransient<ListPortfolioProjectsUseCase>();

        return services;
    }
}
