namespace Catalogue.Application.Products.Queries.GetProducts
{
    public record ProductListItemDto(Guid Id, 
        string Name, 
        string Status, 
        string Description, 
        Guid? ImageId)
    {
    }
}
