using Catalogue.Application.Common.Abstractions.Persistence;
using Catalogue.Application.Common.Abstractions.Persistence.Repositories;
using Catalogue.Application.Common.Results;
using Catalogue.Domaine.Common.Results;

namespace Catalogue.Application.Companies.Commands.Activate
{
    public class ActivateCompanyHandler(ICompanyRepository companyRepository, IUnitOfWork unitOfWork)
    {
        private readonly ICompanyRepository _companyRepository = companyRepository;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<Result> Handle(ActivateCompanyCommand command, CancellationToken ct)
        {
            var company = await _companyRepository.GetCompanyByIdAsync(command.Id, ct);
            if (company is null)
                return Result.Fail(ApplicationErrors.NotFound("Company", command.Id));

            var result = company.Activate();
            if (result.IsFailure)
                return result;

            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success();
        }
    }
}
