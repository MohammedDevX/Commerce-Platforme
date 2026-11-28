using Catalogue.Application.Common.Abstractions.Persistence;
using Catalogue.Application.Common.Abstractions.Persistence.Repositories;
using Catalogue.Application.Common.Exceptions;
using Catalogue.Domaine.Entities;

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

        public async Task Handle(UpdateProductCommand command, CancellationToken ct)
        {
            var product = await _productRepository.GetProductByIdAsync(command.Id, ct) 
                ?? throw new NotFoundException(nameof(Product), command.Id);

            if (_companyRepository.GetCompanyByIdAsync(command.CompanyId, ct) is null)
                throw new NotFoundException(nameof(Company), command.CompanyId);
    
            product.Update(command.CompanyId, command.Name, command.Description, command.BrandId);

            await _unitOfWork.SaveChangesAsync(ct);
        }
    }
}
