using Microsoft.Extensions.Options;
using Portfolio.Infrastructure.GitHub;

namespace Portfolio.Infrastructure.UnitTests.GitHub;

public sealed class ConfiguredFeaturedProjectCatalogTests
{
    [Fact]
    public void ListFeaturedRepositoryNamesInPinOrder_ReturnsConfiguredNamesInOrder()
    {
        var catalog = CreateCatalog("second", "first");

        catalog.ListFeaturedRepositoryNamesInPinOrder().ShouldBe(["second", "first"]);
    }

    [Fact]
    public void ListFeaturedRepositoryNamesInPinOrder_TrimsAndSkipsBlankNames()
    {
        var catalog = CreateCatalog("  padded  ", "", "   ");

        catalog.ListFeaturedRepositoryNamesInPinOrder().ShouldBe(["padded"]);
    }

    [Fact]
    public void ListFeaturedRepositoryNamesInPinOrder_WithoutConfiguration_ReturnsEmptyList()
    {
        CreateCatalog().ListFeaturedRepositoryNamesInPinOrder().ShouldBeEmpty();
    }

    private static ConfiguredFeaturedProjectCatalog CreateCatalog(params string[] repositoryNames) =>
        new(Options.Create(new FeaturedProjectsOptions { RepositoryNames = [.. repositoryNames] }));
}
