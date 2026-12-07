namespace CommercePlatform.Api.src.Modules.Catalogue.Dtos.Requests.Products
{
    public sealed record UpdateProductRequestDto(
        Guid CompanyId, 
        string Name, 
        string Description, 
        Guid BrandId)
    {
    }
}
