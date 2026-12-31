using Catalogue.Domaine.Common.Results;

namespace Catalogue.Application.Common.Errors
{
    public static class GetProductsErrors
    {
        public static Error InvalidPageNumber =>
            new("GetProducts.PageNumber.Invalid", "Invalid argument pageNumber");

        public static Error InvalidPageSize =>
            new("GetProducts.PageSize.Invalid", "Invalid argument pageSize");
    }
}
