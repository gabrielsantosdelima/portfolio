namespace Portfolio.Application.Projects;

public interface IFeaturedProjectCatalog
{
    IReadOnlyList<string> ListFeaturedRepositoryNamesInPinOrder();
}
