using Portfolio.Api.Configuration;
using Portfolio.Api.Endpoints;
using Portfolio.Application;
using Portfolio.Infrastructure;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddFrontendCorsPolicy(builder.Configuration);
builder.Services.AddApplicationUseCases();
builder.Services.AddGitHubProjectsInfrastructure(builder.Configuration);
builder.Services.AddProblemDetails();
builder.Services.AddOpenApi();
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseCors(FrontendCorsServiceCollectionExtensions.FrontendCorsPolicyName);
app.MapHealthChecks("/health");
app.MapProjectEndpoints();

app.Run();
