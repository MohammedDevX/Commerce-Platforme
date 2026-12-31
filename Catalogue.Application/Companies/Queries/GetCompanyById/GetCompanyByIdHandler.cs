using Catalogue.Application.Common.Abstractions.Persistence.Queries;
using Catalogue.Domaine.Common.Results;
using Catalogue.Domaine.Entities.Errors;

namespace Catalogue.Application.Companies.Queries.GetCompanyById
{
    public class GetCompanyByIdHandler
    {
        private readonly ICompanyQueries _companyQueries;

        public GetCompanyByIdHandler(ICompanyQueries companyQueries)
        {
            _companyQueries = companyQueries;
        }

        public async Task<Result<CompanyDetailsDto>> Handle(GetCompanyByIdQuery query, CancellationToken ct)
        {
            var company = await _companyQueries.GetCompanyByIdAsync(query.Id, ct);
            if (company is null)
                return Result<CompanyDetailsDto>.Fail(CompanyErrors.NotFound(query.Id));

            return Result<CompanyDetailsDto>.Success(company);
        }
    }
}


