using Catalogue.Domaine.Common.Results;
using Catalogue.Domaine.Enums;

namespace Catalogue.Application.Common.Errors
{
    public static class GetProductsErrors
    {
        public static Error InvalidPageNumber =>
            new("GetProducts.PageNumber.Invalid", "Invalid argument pageNumber", ErrorType.Validation);

        public static Error InvalidPageSize =>
            new("GetProducts.PageSize.Invalid", "Invalid argument pageSize", ErrorType.Validation);
    }
}
