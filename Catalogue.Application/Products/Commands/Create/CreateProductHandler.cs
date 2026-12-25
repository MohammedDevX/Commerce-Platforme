using Catalogue.Application.Common.Abstractions.Persistence;
using Catalogue.Application.Common.Abstractions.Persistence.Repositories;
using Catalogue.Application.Common.Results;
using Catalogue.Domaine.Common.Results;
using Catalogue.Domaine.Entities;

namespace Catalogue.Application.Products.Commands.Create
{
    public class CreateProductHandler
    {
        private readonly ICompanyRepository _companyRepository;
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateProductHandler(ICompanyRepository companyRepository,
            IProductRepository productRepository,
            IUnitOfWork unitOfWork)
        {
            _companyRepository = companyRepository;
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result<CreateProductResponseDto>> Handle(CreateProductCommand command, CancellationToken ct)
        {
            var isCompanyExists = await _companyRepository.ExistsAsync(command.companyId, ct);
            if (!isCompanyExists)
                return Result<CreateProductResponseDto>.Fail(ApplicationErrors.NotFound("Company", command.companyId));

            var result = Product.Create(command.companyId, command.name, command.description, command.brandId);
            if (result.IsFailure)
                return Result<CreateProductResponseDto>.Fail(result.Error);

            var product = result.Value!;
            _productRepository.Add(product);
            await _unitOfWork.SaveChangesAsync(ct);

            return Result<CreateProductResponseDto>.Success(new CreateProductResponseDto(product.Id,
                product.CompanyId,
                product.Name,
                product.Status.ToString(),
                product.Description,
                product.BrandId));
        }
    }
}
