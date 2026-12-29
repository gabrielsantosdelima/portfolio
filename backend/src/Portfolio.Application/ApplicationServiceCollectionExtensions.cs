using Microsoft.Extensions.DependencyInjection;
using Portfolio.Application.About;
using Portfolio.Application.Articles;
using Portfolio.Application.Certifications;
using Portfolio.Application.Contact;
using Portfolio.Application.Experience;
using Portfolio.Application.Projects;
using Portfolio.Application.Resume;
using Portfolio.Application.Skills;

namespace Portfolio.Application;

public static class ApplicationServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationUseCases(this IServiceCollection services)
    {
        services.AddTransient<ListPortfolioProjectsUseCase>();
        services.AddTransient<ListPortfolioProjectsWithFeaturedFirstUseCase>();
        services.AddTransient<GetProjectReadmeUseCase>();
        services.AddTransient<ListLanguageUsageUseCase>();
        services.AddTransient<ListExperienceTimelineUseCase>();
        services.AddTransient<ListCertificationsUseCase>();
        services.AddTransient<GetAboutProfileUseCase>();
        services.AddTransient<GetProfilePhotoUseCase>();
        services.AddTransient<ListLatestArticlesUseCase>();
        services.AddTransient<ListSkillsGroupedByCategoryUseCase>();
        services.AddTransient<DownloadCurrentResumeUseCase>();
        services.AddTransient<ListResumeHighlightsUseCase>();
        services.AddTransient<ListEmployerSkillsUseCase>();
        services.AddTransient<SendContactMessageUseCase>();

        return services;
    }
}
