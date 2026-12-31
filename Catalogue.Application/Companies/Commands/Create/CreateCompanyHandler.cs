using Catalogue.Application.Common.Abstractions.Persistence;
using Catalogue.Application.Common.Abstractions.Persistence.Repositories;
using Catalogue.Application.Companies.Commands.Create;
using Catalogue.Domaine.Common.Results;
using Catalogue.Domaine.Entities;

namespace Catalogue.Application.Companies.Command.Create
{
    public class CreateCompanyHandler(ICompanyRepository companyRepository, IUnitOfWork unitOfWork)
    {
        private readonly ICompanyRepository _companyRepository = companyRepository;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<Result<CreateCompanyResponseDto>> Handle(
            CreateCompanyCommand command, 
            CancellationToken ct
        )
        {
            var result = Company.Create(command.Name);
            if (result.IsFailure)
                return Result<CreateCompanyResponseDto>.Fail(result.Error);

            var company = result.Value!;
            _companyRepository.Add(company, ct);
            await _unitOfWork.SaveChangesAsync(ct);

            return Result<CreateCompanyResponseDto>
                .Success(new CreateCompanyResponseDto(company.Id, company.Name));
        }
    }
}
