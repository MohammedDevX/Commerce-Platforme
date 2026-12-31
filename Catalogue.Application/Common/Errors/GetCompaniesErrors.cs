using Catalogue.Domaine.Common.Results;

namespace Catalogue.Application.Common.Errors
{
    public static class GetCompaniesErrors
    {
        public static Error InvalidPageNumber =>
            new("GetCompanies.PageNumber.Invalid", "Invalid argument pageNumber");

        public static Error InvalidPageSize =>
            new("GetCompanies.PageSize.Invalid", "Invalid argument pageSize");
    }
}
