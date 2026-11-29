using Catalogue.Application.Common.Abstractions.Persistence;
using Catalogue.Application.Common.Abstractions.Persistence.Repositories;
using Catalogue.Application.Common.Abstractions.Storage;
using Catalogue.Application.Common.Exceptions;
using Catalogue.Application.Common.Generators;
using Catalogue.Application.Common.IO;
using Catalogue.Application.Products.Commands.ProductImage.Validations;
using Catalogue.Domaine.Entities;

namespace Catalogue.Application.Products.Commands.ProductImage.AddImage
{
    public class AddProductImageHandler(
        IFileStorage fileStorage,
        IUnitOfWork unitOfWork,
        IProductRepository productRepository,
        FileUploadValidator fileUploadValidator,
        FileSignatureValidator fileSignatureValidator
        )
    {
        private readonly IFileStorage _fileStorage = fileStorage;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IProductRepository _productRepository = productRepository;
        private readonly FileUploadValidator _fileUploadValidator = fileUploadValidator;
        private readonly FileSignatureValidator _fileSignatureValidator = fileSignatureValidator;
        public async Task Handle(AddProductImageCommand command, CancellationToken ct)
        {
            var header = await StreamHeaderReader.ReadPrefixAsync(command.Content);

            _fileSignatureValidator.ValidateSignature(command.FileName, header);

            _fileUploadValidator.Validate(command.FileName, command.ContentType, command.Size);

            var product = await _productRepository.GetProductByIdWithImages(command.ProductId, ct)
                ?? throw new NotFoundException(nameof(Product), command.ProductId);

            string fileKey = FileKeyGenerator.Generate(product.Id, command.FileName);

            product.AddImage(fileKey, command.ContentType, command.Size);

            await _fileStorage.SaveAsync(command.Content, command.FileName, fileKey, ct);

            try
            {
                await _unitOfWork.SaveChangesAsync(ct);
            }
            catch (Exception)
            {
                _fileStorage.Delete(fileKey);
                // Log the exception 
                throw;
            }
        }
    }
}
