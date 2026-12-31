using Catalogue.Domaine.Common.Results;
using Catalogue.Domaine.Enums;

namespace Catalogue.Application.Common.Errors
{
    public static class GetCompaniesErrors
    {
        public static Error InvalidPageNumber =>
            new("GetCompanies.PageNumber.Invalid", "Invalid argument pageNumber", ErrorType.Validation);

        public static Error InvalidPageSize =>
            new("GetCompanies.PageSize.Invalid", "Invalid argument pageSize", ErrorType.Validation);
    }
}
