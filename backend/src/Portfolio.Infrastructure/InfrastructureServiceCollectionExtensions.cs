using System.Net.Http.Headers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Portfolio.Application.About;
using Portfolio.Application.Articles;
using Portfolio.Application.Certifications;
using Portfolio.Application.Contact;
using Portfolio.Application.Experience;
using Portfolio.Application.Projects;
using Portfolio.Application.Resume;
using Portfolio.Application.Skills;
using Portfolio.Infrastructure.About;
using Portfolio.Infrastructure.Articles;
using Portfolio.Infrastructure.Certifications;
using Portfolio.Infrastructure.Email;
using Portfolio.Infrastructure.Experience;
using Portfolio.Infrastructure.GitHub;
using Portfolio.Infrastructure.Markdown;
using Portfolio.Infrastructure.Resume;
using Portfolio.Infrastructure.Skills;

namespace Portfolio.Infrastructure;

public static class InfrastructureServiceCollectionExtensions
{
    private const string GitHubJsonMediaType = "application/vnd.github+json";
    private const string GitHubApiVersionHeaderName = "X-GitHub-Api-Version";
    private const string GitHubApiVersion = "2022-11-28";
    private const string UserAgentProductName = "Portfolio.Api";
    private const string UserAgentProductVersion = "1.0";

    public static IServiceCollection AddGitHubProjectsInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<GitHubOptions>()
            .Bind(configuration.GetSection(GitHubOptions.ConfigurationSectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddHybridCache();

        services.AddHttpClient<IGitHubApiClient, GitHubApiClient>(GitHubApiClient.HttpClientName, ConfigureGitHubHttpClient)
            .AddStandardResilienceHandler(resilienceOptions =>
                configuration.GetSection(GitHubOptions.ResilienceConfigurationSectionName).Bind(resilienceOptions));

        services.AddTransient<IGitHubRepositoryProvider, CachedGitHubRepositoryProvider>();

        services.AddHttpClient<IGitHubReadmeApiClient, GitHubReadmeApiClient>(GitHubReadmeApiClient.HttpClientName, ConfigureGitHubHttpClient)
            .AddStandardResilienceHandler(resilienceOptions =>
                configuration.GetSection(GitHubOptions.ResilienceConfigurationSectionName).Bind(resilienceOptions));

        services.AddHttpClient<IGitHubLanguageApiClient, GitHubLanguageApiClient>(GitHubLanguageApiClient.HttpClientName, ConfigureGitHubHttpClient)
            .AddStandardResilienceHandler(resilienceOptions =>
                configuration.GetSection(GitHubOptions.ResilienceConfigurationSectionName).Bind(resilienceOptions));

        services.AddTransient<IGitHubLanguageUsageProvider, CachedGitHubLanguageUsageProvider>();
        services.AddTransient<IGitHubReadmeProvider, CachedGitHubReadmeProvider>();
        services.AddSingleton<IMarkdownRenderer, SanitizedMarkdownRenderer>();

        services.AddOptions<FeaturedProjectsOptions>()
            .Bind(configuration.GetSection(FeaturedProjectsOptions.ConfigurationSectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<IFeaturedProjectCatalog, ConfiguredFeaturedProjectCatalog>();

        return services;
    }

    public static IServiceCollection AddConfiguredSkillsInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<SkillsOptions>()
            .Bind(configuration.GetSection(SkillsOptions.ConfigurationSectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<ISkillCatalog, ConfiguredSkillCatalog>();

        return services;
    }

    public static IServiceCollection AddJsonFileExperienceInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<ExperienceDataOptions>()
            .Bind(configuration.GetSection(ExperienceDataOptions.ConfigurationSectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<IExperienceCatalog, JsonFileExperienceCatalog>();

        return services;
    }

    public static IServiceCollection AddJsonFileCertificationInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<CertificationDataOptions>()
            .Bind(configuration.GetSection(CertificationDataOptions.ConfigurationSectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<ICertificationCatalog, JsonFileCertificationCatalog>();

        return services;
    }

    public static IServiceCollection AddJsonFileAboutInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<AboutDataOptions>()
            .Bind(configuration.GetSection(AboutDataOptions.ConfigurationSectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<IAboutProfileCatalog, JsonFileAboutProfileCatalog>();

        return services;
    }

    public static IServiceCollection AddFileSystemProfilePhotoInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<ProfilePhotoOptions>()
            .Bind(configuration.GetSection(ProfilePhotoOptions.ConfigurationSectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<IProfilePhotoStorage, FileSystemProfilePhotoStorage>();

        return services;
    }

    public static IServiceCollection AddDevToArticlesInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<DevToOptions>()
            .Bind(configuration.GetSection(DevToOptions.ConfigurationSectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddHybridCache();

        services.AddHttpClient<IDevToFeedClient, DevToFeedClient>(DevToFeedClient.HttpClientName, ConfigureDevToHttpClient)
            .AddStandardResilienceHandler(resilienceOptions =>
                configuration.GetSection(DevToOptions.ResilienceConfigurationSectionName).Bind(resilienceOptions));

        services.AddTransient<IArticleFeedProvider, CachedArticleFeedProvider>();

        return services;
    }

    public static IServiceCollection AddFileSystemResumeInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<ResumeStorageOptions>()
            .Bind(configuration.GetSection(ResumeStorageOptions.ConfigurationSectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddSingleton<IResumeFileStorage, FileSystemResumeStorage>();
        services.AddSingleton<IResumeTextReader, PdfResumeTextReader>();

        return services;
    }

    public static IServiceCollection AddSmtpEmailInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<SmtpEmailOptions>()
            .Bind(configuration.GetSection(SmtpEmailOptions.ConfigurationSectionName))
            .ValidateOnStart();
        services.AddSingleton<IValidateOptions<SmtpEmailOptions>, SmtpEmailOptionsValidator>();

        services.AddSingleton<SmtpEmailSender>();
        services.AddSingleton<UnconfiguredEmailSender>();
        services.AddSingleton<IEmailSender>(serviceProvider =>
            serviceProvider.GetRequiredService<IOptions<SmtpEmailOptions>>().Value.IsConfigured
                ? serviceProvider.GetRequiredService<SmtpEmailSender>()
                : serviceProvider.GetRequiredService<UnconfiguredEmailSender>());

        return services;
    }

    private static void ConfigureDevToHttpClient(IServiceProvider serviceProvider, HttpClient httpClient)
    {
        var devToOptions = serviceProvider.GetRequiredService<IOptions<DevToOptions>>().Value;

        httpClient.BaseAddress = devToOptions.FeedBaseUrl;
        httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/rss+xml"));
        httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/xml", 0.9));
        httpClient.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue(UserAgentProductName, UserAgentProductVersion));
    }

    private static void ConfigureGitHubHttpClient(IServiceProvider serviceProvider, HttpClient httpClient)
    {
        var gitHubOptions = serviceProvider.GetRequiredService<IOptions<GitHubOptions>>().Value;

        httpClient.BaseAddress = gitHubOptions.ApiBaseUrl;
        httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue(GitHubJsonMediaType));
        httpClient.DefaultRequestHeaders.UserAgent.Add(new ProductInfoHeaderValue(UserAgentProductName, UserAgentProductVersion));
        httpClient.DefaultRequestHeaders.Add(GitHubApiVersionHeaderName, GitHubApiVersion);

        if (!string.IsNullOrWhiteSpace(gitHubOptions.AccessToken))
        {
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", gitHubOptions.AccessToken);
        }
    }
}
