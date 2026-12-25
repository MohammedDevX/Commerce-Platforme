using Catalogue.Application.Common.Abstractions.Persistence;
using Catalogue.Application.Common.Abstractions.Persistence.Repositories;
using Catalogue.Application.Common.Abstractions.Storage;
using Catalogue.Application.Common.Files;
using Catalogue.Application.Common.Generators;
using Catalogue.Application.Common.IO;
using Catalogue.Application.Common.Results;
using Catalogue.Domaine.Common.Results;

namespace Catalogue.Application.Products.Commands.ProductImage.AddImage
{
    public class AddProductImageHandler(
        IUnitOfWork unitOfWork,
        IProductRepository productRepository,
        FileMetadataValidator fileUploadValidator,
        FileSignatureValidator fileSignatureValidator,
        FileSignatureDefinitions fileSignatureDefinitions,
        IFileStorageResolver resolver
            )
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IProductRepository _productRepository = productRepository;
        private readonly FileMetadataValidator _fileUploadValidator = fileUploadValidator;
        private readonly FileSignatureValidator _fileSignatureValidator = fileSignatureValidator;
        private readonly FileSignatureDefinitions _fileSignatureDefinitions = fileSignatureDefinitions;
        private readonly IFileStorageResolver _resolver = resolver;

        public async Task<Result> Handle(AddProductImageCommand command, CancellationToken ct)
        {
            var product = await _productRepository.GetProductByIdWithImages(command.ProductId, ct);
            if (product is null)
                return Result.Fail(ApplicationErrors.NotFound("Product", command.ProductId));

            string fileExtension = Path.GetExtension(command.FileName).ToLowerInvariant();

            ReadOnlyMemory<byte> header;
            try
            {
                if (!_fileSignatureDefinitions.TryGetSignatureDefinition(fileExtension, out var definition) ||
                    definition is null)
                    return Result.Fail(ApplicationErrors.Validation(
                        "ProductImage.Extension.Unsupported",
                        "The current extension does not have a validated signature"));

                header = await StreamHeaderReader.ReadPrefixAsync(
                    command.Content, command.FileName, definition, ct);

                _fileSignatureValidator.ValidateSignature(fileExtension, header);
                _fileUploadValidator.Validate(fileExtension, command.ContentType, command.Size);
            }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException)
            {
                return Result.Fail(ApplicationErrors.Validation("ProductImage.Validation.Invalid", ex.Message));
            }

            string fileKey = FileKeyGenerator.Generate(product.Id, command.FileName);

            var result = product.AddImage(fileKey, command.ContentType, command.Size);
            if (result.IsFailure)
                return result;

            var fileStorage = _resolver.Resolve();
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

            return Result.Success();
        }
    }
}
