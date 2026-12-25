using Catalogue.Application.Common.Abstractions.Persistence;
using Catalogue.Application.Common.Abstractions.Persistence.Repositories;
using Catalogue.Application.Common.Results;
using Catalogue.Domaine.Common.Results;

namespace Catalogue.Application.Products.Commands.Activate
{
    public class ActivateProductHandler
    {
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ActivateProductHandler(IProductRepository productRepository, IUnitOfWork unitOfWork)
        {
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(ActivateProductCommand command, CancellationToken ct)
        {
            var product = await _productRepository.GetProductByIdAsync(command.Id, ct);
            if (product is null)
                return Result.Fail(ApplicationErrors.NotFound("Product", command.Id));

            var result = product.ActivateProduct();
            if (result.IsFailure)
                return result;

            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success();
        }
    }
}
