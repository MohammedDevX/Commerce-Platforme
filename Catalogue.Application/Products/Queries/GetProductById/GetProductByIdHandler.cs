using Catalogue.Application.Common.Abstractions.Persistence.Queries;
using Catalogue.Application.Common.Results;
using Catalogue.Domaine.Common.Results;

namespace Catalogue.Application.Products.Queries.GetProductById
{
    public class GetProductByIdHandler
    {
        private readonly IProductQueries _productQueries;

        public GetProductByIdHandler(IProductQueries productQueries)
        {
            _productQueries = productQueries;
        }

        public async Task<Result<ProductDetailsDto>> Handle(GetProductByIdQuery query, CancellationToken ct)
        {
            var product = await _productQueries.GetByIdAsync(query.Id, ct);
            if (product is null)
                return Result<ProductDetailsDto>.Fail(ApplicationErrors.NotFound("Product", query.Id));

            return Result<ProductDetailsDto>.Success(product);
        }
    }
}
