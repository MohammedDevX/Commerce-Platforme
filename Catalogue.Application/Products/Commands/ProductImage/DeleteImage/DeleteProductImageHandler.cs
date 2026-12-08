using Catalogue.Application.Common.Abstractions.Persistence;
using Catalogue.Application.Common.Abstractions.Persistence.Repositories;
using Catalogue.Application.Common.Abstractions.Storage;
using Catalogue.Application.Common.Exceptions;
using Catalogue.Application.Common.Options;
using Catalogue.Domaine.Entities;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Catalogue.Application.Products.Commands.ProductImage.DeleteImage
{
    public class DeleteProductImageHandler
    {
        private readonly IProductRepository _productRepository;
        private readonly IFileStorage _fileStorage;
        private readonly IUnitOfWork _unitOfWork;
        private readonly DefaultStorageStrategyOption _options;
        private readonly IServiceProvider _serviceProvider;

        public DeleteProductImageHandler(
            IProductRepository productRepository,
            IUnitOfWork unitOfWork,
            IOptions<DefaultStorageStrategyOption> options,
            IServiceProvider serviceProvider)
        {
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
            _options = options.Value;
            _serviceProvider = serviceProvider;
            _fileStorage = _serviceProvider.GetRequiredKeyedService<IFileStorage>(_options.Strategy);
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
