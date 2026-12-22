using Catalogue.Application.Common.Abstractions.Persistence;
using Catalogue.Application.Common.Abstractions.Persistence.Repositories;
using Catalogue.Application.Common.Abstractions.Storage;
using Catalogue.Application.Common.Exceptions;
using Catalogue.Application.Common.Files;
using Catalogue.Application.Common.Generators;
using Catalogue.Application.Common.IO;
using Catalogue.Application.Common.Options;
using Catalogue.Domaine.Entities;
using Microsoft.Extensions.Options;

namespace Catalogue.Application.Products.Commands.ProductImage.AddImage
{
    public class AddProductImageHandler(
        IUnitOfWork unitOfWork,
        IProductRepository productRepository,
        FileMetadataValidator fileUploadValidator,
        FileSignatureValidator fileSignatureValidator,
        FileSignatureDefinitions fileSignatureDefinitions,
        IOptions<DefaultStorageStrategyOption> options,
        IFileStorageResolver resolver
            )
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IProductRepository _productRepository = productRepository;
        private readonly FileMetadataValidator _fileUploadValidator = fileUploadValidator;
        private readonly FileSignatureValidator _fileSignatureValidator = fileSignatureValidator;
        private readonly FileSignatureDefinitions _fileSignatureDefinitions = fileSignatureDefinitions;
        private readonly DefaultStorageStrategyOption _options = options.Value;
        private readonly IFileStorageResolver _resolver = resolver;

        public async Task Handle(AddProductImageCommand command, CancellationToken ct)
        {
            var product = await _productRepository.GetProductByIdWithImages(command.ProductId, ct)
                ?? throw new NotFoundException(nameof(Product), command.ProductId);

            string fileExtension = Path.GetExtension(command.FileName).ToLowerInvariant();

            if (!_fileSignatureDefinitions.TryGetSignatureDefinition(fileExtension, out var definition) ||
                definition is null)
                throw new ArgumentException("The current extension do not have validate signature ");

            var header = await StreamHeaderReader.ReadPrefixAsync(
                command.Content, command.FileName, definition, ct);

            _fileSignatureValidator.ValidateSignature(fileExtension, header);

            _fileUploadValidator.Validate(fileExtension, command.ContentType, command.Size);

            string fileKey = FileKeyGenerator.Generate(product.Id, command.FileName);

            product.AddImage(fileKey, command.ContentType, command.Size);

            var fileStorage = _resolver.Resolve(_options.Strategy);
            await fileStorage.SaveAsync(new ImageUpload(command.Content, command.ContentType, command.FileName, command.Size, fileKey), ct);

            try
            {
                await _unitOfWork.SaveChangesAsync(ct);
            }
            catch (Exception)
            {
                await fileStorage.Delete(fileKey, ct);
                // Log the exception 
                throw;
            }
        }
    }
}
