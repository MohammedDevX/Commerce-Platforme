using Catalogue.Application.Products.Queries.ProductImage.GetProductImage;

namespace Catalogue.Application.Common.Abstractions.Persistence.Queries
{
    public interface IProductImageQuery
    {
        public Task<ProductImageDetailsDto?> GetByIdAsync(Guid id, CancellationToken ct); 
    }
}
