using Catalogue.Application.Common.Abstractions.Persistence;
using Catalogue.Application.Common.Abstractions.Persistence.Repositories;
using Catalogue.Domaine.Common.Results;
using Catalogue.Domaine.Entities.Errors;

namespace Catalogue.Application.Companies.Commands.Update
{
    public class UpdateCompanyHandler
    {
        private readonly ICompanyRepository _companyRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateCompanyHandler(ICompanyRepository companyRepository, IUnitOfWork unitOfWork)
        {
            _companyRepository = companyRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(UpdateCompanyCommand command, CancellationToken ct)
        {
            var company = await _companyRepository.GetCompanyByIdAsync(command.Id, ct);
            if (company is null)
                return Result.Fail(CompanyErrors.NotFound(command.Id));

            // Company already tracked by EF so he detect changes
            var result = company.Rename(command.Name);
            if (result.IsFailure)
                return result;

            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success();
        }
    }
}


