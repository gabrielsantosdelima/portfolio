using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Portfolio.Application.Skills;
using Portfolio.Domain.Skills;
using Portfolio.Infrastructure.Skills;

namespace Portfolio.Infrastructure.UnitTests.Skills;

public sealed class ConfiguredSkillCatalogTests
{
    [Fact]
    public void ListAllSkills_ReturnsConfiguredSkillsInConfiguredOrder()
    {
        using var serviceProvider = BuildServiceProvider(
            ("Skills:Items:0:Name", "C#"),
            ("Skills:Items:0:Category", "Backend"),
            ("Skills:Items:0:IconIdentifier", "csharp"),
            ("Skills:Items:1:Name", "Angular"),
            ("Skills:Items:1:Category", "Frontend"),
            ("Skills:Items:1:IconIdentifier", "angular"));

        var skills = serviceProvider.GetRequiredService<ISkillCatalog>().ListAllSkills();

        skills.ShouldBe([new Skill("C#", "Backend", "csharp"), new Skill("Angular", "Frontend", "angular")]);
    }

    [Fact]
    public void ListAllSkills_ReadsTheOptionalSubcategory()
    {
        using var serviceProvider = BuildServiceProvider(
            ("Skills:Items:0:Name", "RabbitMQ"),
            ("Skills:Items:0:Category", "Backend"),
            ("Skills:Items:0:IconIdentifier", "rabbitmq"),
            ("Skills:Items:0:Subcategory", "Messaging"));

        var skills = serviceProvider.GetRequiredService<ISkillCatalog>().ListAllSkills();

        skills.ShouldBe([new Skill("RabbitMQ", "Backend", "rabbitmq", "Messaging")]);
    }

    [Fact]
    public void ListAllSkills_WithoutConfiguredSkills_ReturnsEmptyList()
    {
        using var serviceProvider = BuildServiceProvider();

        serviceProvider.GetRequiredService<ISkillCatalog>().ListAllSkills().ShouldBeEmpty();
    }

    [Theory]
    [InlineData("Name")]
    [InlineData("Category")]
    [InlineData("IconIdentifier")]
    public void SkillsOptions_WhenEntryMissesRequiredField_FailsValidation(string missingField)
    {
        var configuredFields = new Dictionary<string, string>
        {
            ["Name"] = "C#",
            ["Category"] = "Backend",
            ["IconIdentifier"] = "csharp",
        };
        configuredFields.Remove(missingField);
        using var serviceProvider = BuildServiceProvider(
            [.. configuredFields.Select(field => ($"Skills:Items:0:{field.Key}", field.Value))]);

        Should.Throw<OptionsValidationException>(() => serviceProvider.GetRequiredService<IOptions<SkillsOptions>>().Value);
    }

    private static ServiceProvider BuildServiceProvider(params (string Key, string Value)[] configurationValues)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(configurationValues.Select(value => KeyValuePair.Create(value.Key, (string?)value.Value)))
            .Build();

        return new ServiceCollection()
            .AddConfiguredSkillsInfrastructure(configuration)
            .BuildServiceProvider();
    }
}
