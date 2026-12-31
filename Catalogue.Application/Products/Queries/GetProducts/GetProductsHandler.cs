using Catalogue.Application.Common.Abstractions.Persistence.Queries;
using Catalogue.Application.Common.Errors;
using Catalogue.Application.Common.Models;
using Catalogue.Domaine.Common.Results;

namespace Catalogue.Application.Products.Queries.GetProducts
{
    public class GetProductsHandler
    {
        private readonly IProductQueries _productQueries;

        public GetProductsHandler(IProductQueries productQueries)
        {
            _productQueries = productQueries;
        }

        public async Task<Result<PageResult<ProductListItemDto>>> Handle(GetProductsQuery query, CancellationToken ct)
        {
            if (query.pageSize <= 0 || query.pageSize > 100)
                return Result<PageResult<ProductListItemDto>>.Fail(GetProductsErrors.InvalidPageSize);

            if (query.pageNumber <= 0)
                return Result<PageResult<ProductListItemDto>>.Fail(GetProductsErrors.InvalidPageNumber);

            var result = await _productQueries.GetAllAsync(query.pageSize, query.pageNumber, ct);
            var resultCount = await _productQueries.GetProductsCountAsync(ct);

            return Result<PageResult<ProductListItemDto>>.Success(
                new PageResult<ProductListItemDto>(result, resultCount, query.pageNumber, query.pageSize));
        }
    }
}

