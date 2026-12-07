using Catalogue.Application.Common.Abstractions.Persistence;
using Catalogue.Application.Common.Abstractions.Persistence.Repositories;
using Catalogue.Application.Common.Abstractions.Storage;
using Catalogue.Application.Common.Exceptions;
using Catalogue.Domaine.Entities;

namespace Catalogue.Application.Products.Commands.ProductImage.DeleteImage
{
    public class DeleteProductImageHandler
    {
        private readonly IProductRepository _productRepository;
        private readonly IFileStorage _fileStorage;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteProductImageHandler(
            IProductRepository productRepository,
            IUnitOfWork unitOfWork,
            IFileStorage fileStorage)
        {
            _productRepository = productRepository;
            _fileStorage = fileStorage;
            _unitOfWork = unitOfWork;
        }

        public async Task HandleAsync(DeleteProductImageCommand command, CancellationToken ct)
        {
            var product = await _productRepository.GetProductByIdWithImages(command.ProductId, ct)
                ?? throw new NotFoundException(nameof(Product), command.ProductId);

            var fileKey = product.RemoveImage(command.ImageId);
            await _unitOfWork.SaveChangesAsync(ct);

            await _fileStorage.Delete(fileKey, ct);
        }
    }
}
