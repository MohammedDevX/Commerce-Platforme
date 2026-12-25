using Catalogue.Application.Common.Abstractions.Persistence;
using Catalogue.Application.Common.Abstractions.Persistence.Repositories;
using Catalogue.Application.Common.Results;
using Catalogue.Domaine.Common.Results;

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
                return Result.Fail(ApplicationErrors.NotFound("Company", command.Id));

            _companyRepository.Delete(company);

            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success();
        }
    }
}
