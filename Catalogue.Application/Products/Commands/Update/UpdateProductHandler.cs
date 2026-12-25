using Catalogue.Application.Common.Abstractions.Persistence;
using Catalogue.Application.Common.Abstractions.Persistence.Repositories;
using Catalogue.Application.Common.Results;
using Catalogue.Domaine.Common.Results;

namespace Catalogue.Application.Products.Commands.Update
{
    public class UpdateProductHandler
    {
        private readonly IProductRepository _productRepository;
        private readonly ICompanyRepository _companyRepository;
        private readonly IUnitOfWork _unitOfWork;
        // Warning : inject the brand repos to verify if the brandId exists or not

        public UpdateProductHandler(
            IProductRepository productRepository,
            IUnitOfWork unitOfWork,
            ICompanyRepository companyRepository)
        {
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
            _companyRepository = companyRepository;
        }

        public async Task<Result> Handle(UpdateProductCommand command, CancellationToken ct)
        {
            var product = await _productRepository.GetProductByIdAsync(command.Id, ct);
            if (product is null)
                return Result.Fail(ApplicationErrors.NotFound("Product", command.Id));

            var company = await _companyRepository.GetCompanyByIdAsync(command.CompanyId, ct);
            if (company is null)
                return Result.Fail(ApplicationErrors.NotFound("Company", command.CompanyId));

            var result = product.Update(command.CompanyId, command.Name, command.Description, command.BrandId);
            if (result.IsFailure)
                return result;

            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success();
        }
    }
}
