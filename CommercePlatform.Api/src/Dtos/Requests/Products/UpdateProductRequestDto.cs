namespace CommercePlatform.Api.src.Dtos.Requests.Products
{
    public sealed record UpdateProductRequestDto(
        Guid CompanyId, 
        string Name, 
        string Description, 
        Guid BrandId)
    {
    }
}
