using Catalogue.Application.Common.Abstractions.Persistence;
using Catalogue.Application.Common.Abstractions.Persistence.Repositories;
using Catalogue.Application.Common.Abstractions.Storage;
using Catalogue.Application.Common.Exceptions;
using Catalogue.Application.Common.Generators;
using Catalogue.Application.Products.Commands.ProductImage.Validations;
using Catalogue.Domaine.Entities;

namespace Catalogue.Application.Products.Commands.ProductImage.AddImage
{
    public class AddProductImageHandler(
        IFileStorage fileStorage,
        IUnitOfWork unitOfWork,
        IProductRepository productRepository,
        FileUploadValidator fileUploadValidator)
    {
        private readonly IFileStorage _fileStorage = fileStorage;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IProductRepository _productRepository = productRepository;
        private readonly FileUploadValidator _fileUploadValidator = fileUploadValidator;

        public async Task Handle(AddProductImageCommand command, CancellationToken ct)
        {
            var product = await _productRepository.GetProductByIdWithImages(command.ProductId, ct);

            if (product is null)
                throw new NotFoundException(nameof(Product), command.ProductId);

            string fileKey = FileKeyGenerator.Generate(product.Id, command.FileName);
            _fileUploadValidator.Validate(fileKey, command.ContentType, command.Size);

            product.AddImage(fileKey, command.ContentType, command.Size);
            
            await _fileStorage.SaveAsync(command.Content, command.FileName, fileKey, ct);

            try
            {
                await _unitOfWork.SaveChangesAsync(ct);
            } catch (Exception ex)
            {
                // Delete the uploaded image from Disk after implementing DeleteAsync()
                throw;
            }
        }
    }
}
