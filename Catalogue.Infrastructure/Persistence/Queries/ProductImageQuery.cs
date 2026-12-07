using Catalogue.Application.Common.Abstractions.Persistence.Queries;
using Catalogue.Application.Products.Queries.ProductImage.GetProductImage;
using Microsoft.EntityFrameworkCore;

namespace Catalogue.Infrastructure.Persistence.Queries
{
    public class ProductImageQuery(CatalogueDbContext _context) : IProductImageQuery
    {
        public async Task<ProductImageDetailsDto?> GetByIdAsync(Guid id, CancellationToken ct)
        {
            return await _context.ProductImages
                .Where(i => i.Id == id)
                .Select(i => new ProductImageDetailsDto(i.FileKey))
                .FirstOrDefaultAsync(ct);
        }
    }
}
