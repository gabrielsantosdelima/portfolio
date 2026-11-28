using Portfolio.Api.Configuration;
using Portfolio.Api.Endpoints;
using Portfolio.Application;
using Portfolio.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddFrontendCorsPolicy(builder.Configuration);
builder.Services.AddApplicationUseCases();
builder.Services.AddGitHubProjectsInfrastructure(builder.Configuration);
builder.Services.AddConfiguredSkillsInfrastructure(builder.Configuration);
builder.Services.AddFileSystemResumeInfrastructure(builder.Configuration);
builder.Services.AddJsonFileExperienceInfrastructure(builder.Configuration);
builder.Services.AddJsonFileCertificationInfrastructure(builder.Configuration);
builder.Services.AddJsonFileAboutInfrastructure(builder.Configuration);
builder.Services.AddDevToArticlesInfrastructure(builder.Configuration);
builder.Services.AddProblemDetails();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(FrontendCorsServiceCollectionExtensions.FrontendCorsPolicyName);
app.MapHealthChecks("/health");
app.MapProjectEndpoints();
app.MapSkillEndpoints();
app.MapResumeEndpoints();
app.MapExperienceEndpoints();
app.MapCertificationEndpoints();
app.MapAboutEndpoints();
app.MapArticleEndpoints();

app.Run();
