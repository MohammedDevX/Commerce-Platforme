using Catalogue.Application.Common.Abstractions.Persistence;
using Catalogue.Application.Common.Abstractions.Persistence.Repositories;
using Catalogue.Domaine.Common.Results;
using Catalogue.Domaine.Entities.Errors;

namespace Catalogue.Application.Products.Commands.ProductImage.SetPrimaryImage
{
    public class SetPrimaryImageHandler
    {
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public SetPrimaryImageHandler(IProductRepository productRepository, IUnitOfWork unitOfWork)
        {
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<Result> Handle(SetPrimaryImageCommand command, CancellationToken ct)
        {
            var product = await _productRepository.GetProductByIdWithImages(command.ProductId, ct);
            if (product is null)
                return Result.Fail(ProductErrors.NotFound(command.ProductId));

            var result = product.SetPrimaryImage(command.ProductImageId);
            if (result.IsFailure)
                return result;

            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success();
        }
    }
}


