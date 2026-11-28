namespace Catalogue.Application.Products.Commands.Update
{
    public record UpdateProductCommand(Guid Id, 
        Guid CompanyId, 
        string Name, 
        string Description, 
        Guid BrandId)
    {
    }
}
