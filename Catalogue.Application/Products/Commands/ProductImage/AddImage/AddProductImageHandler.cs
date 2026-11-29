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
            var product = await _productRepository.GetProductByIdWithImages(command.ProductId, ct)
                ?? throw new NotFoundException(nameof(Product), command.ProductId);

            var headerBuffer = new byte[12];
            int bytesRead = 0;

            if (command.Content.CanRead)
            {
                long originalPosition = command.Content.CanSeek ? command.Content.Position : 0;

                command.Content.Position = 0;
                try
                {
                    await command.Content.ReadExactlyAsync(headerBuffer.AsMemory(0, headerBuffer.Length), ct);
                    bytesRead = headerBuffer.Length;
                } catch (EndOfStreamException)
                {
                    bytesRead = 0;
                } finally
                {
                    if (command.Content.CanSeek)
                        command.Content.Position = originalPosition;
                }

            }

            ReadOnlySpan<byte> header = headerBuffer.AsSpan(0, bytesRead);

            _fileUploadValidator.Validate(command.FileName, command.ContentType, command.Size, header);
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
