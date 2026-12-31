using Catalogue.Application.Common.Abstractions.Persistence;
using Catalogue.Application.Common.Abstractions.Persistence.Repositories;
using Catalogue.Domaine.Common.Results;
using Catalogue.Domaine.Entities.Errors;

namespace Catalogue.Application.Companies.Commands.Delete
{
    public class DeleteCompanyHandler
    {
        private readonly ICompanyRepository _companyRepository;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteCompanyHandler(ICompanyRepository companyRepository, IUnitOfWork unitOfWork)
        {
            _companyRepository = companyRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(DeleteCompanyCommand command, CancellationToken ct)
        {
            var company = await _companyRepository.GetCompanyByIdAsync(command.Id, ct);
            if (company is null)
                return Result.Fail(CompanyErrors.NotFound(command.Id));

            _companyRepository.Delete(company);

            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success();
        }
    }
}


