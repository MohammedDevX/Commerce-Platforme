using Catalogue.Application.Common.Abstractions.Persistence.Queries;
using Catalogue.Application.Common.Models;
using Catalogue.Application.Common.Results;
using Catalogue.Domaine.Common.Results;

namespace Catalogue.Application.Companies.Queries.GetCompanies
{
    public class GetCompaniesHandler
    {
        private readonly ICompanyQueries _companyQueries;

        public GetCompaniesHandler(ICompanyQueries companyQueries)
        {
            _companyQueries = companyQueries;
        }

        public async Task<Result<PageResult<CompanyListItemDto>>> Handle(GetCompaniesQuery query, CancellationToken ct)
        {
            if (query.pageNumber <= 0)
                return Result<PageResult<CompanyListItemDto>>.Fail(
                    ApplicationErrors.Validation("GetCompanies.PageNumber.Invalid", $"Invalid argument {nameof(query.pageNumber)}"));

            if (query.pageSize <= 0 || query.pageSize > 100)
                return Result<PageResult<CompanyListItemDto>>.Fail(
                    ApplicationErrors.Validation("GetCompanies.PageSize.Invalid", $"Invalid argument {nameof(query.pageSize)}"));

            var result = await _companyQueries.GetCompaniesAsync(query.pageSize, query.pageNumber, ct);
            var totalCount = await _companyQueries.GetTotalAsync(ct);

            return Result<PageResult<CompanyListItemDto>>.Success(
                new PageResult<CompanyListItemDto>(result, totalCount, query.pageNumber, query.pageSize));
        }
    }
}
