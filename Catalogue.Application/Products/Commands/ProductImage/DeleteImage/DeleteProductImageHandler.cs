using Catalogue.Application.Common.Abstractions.Persistence;
using Catalogue.Application.Common.Abstractions.Persistence.Repositories;
using Catalogue.Application.Common.Abstractions.Storage;
using Catalogue.Application.Common.Results;
using Catalogue.Domaine.Common.Results;

namespace Catalogue.Application.Products.Commands.ProductImage.DeleteImage
{
    public class DeleteProductImageHandler
    {
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileStorageResolver _resolver;

        public DeleteProductImageHandler(
            IProductRepository productRepository,
            IUnitOfWork unitOfWork,
            IServiceProvider serviceProvider,
            IFileStorageResolver resolver)
        {
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
            _resolver = resolver;
        }

        public async Task<Result> HandleAsync(DeleteProductImageCommand command, CancellationToken ct)
        {
            var product = await _productRepository.GetProductByIdWithImages(command.ProductId, ct);
            if (product is null)
                return Result.Fail(ApplicationErrors.NotFound("Product", command.ProductId));

            var result = product.RemoveImage(command.ImageId);
            if (result.IsFailure)
                return Result.Fail(result.Error);

            var fileKey = result.Value!;
            await _unitOfWork.SaveChangesAsync(ct);

            var fileStorage = _resolver.Resolve();
            await fileStorage.Delete(fileKey, ct);

            return Result.Success();
        }
    }
}
