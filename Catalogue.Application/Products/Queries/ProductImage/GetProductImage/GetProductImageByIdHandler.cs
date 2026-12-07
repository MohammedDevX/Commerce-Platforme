using Catalogue.Application.Common.Abstractions.Persistence.Queries;
using Catalogue.Application.Common.Abstractions.Storage;
using Catalogue.Application.Common.Exceptions;

namespace Catalogue.Application.Products.Queries.ProductImage.GetProductImage
{
    public class GetProductImageByIdHandler(
        IProductImageQuery _productImageQuery,
        IReadable _readable
    )
    {

        public async Task<string> HandleAsync(GetProductImageByIdRequest request, CancellationToken ct)
        {
            var image = await _productImageQuery.GetByIdAsync(request.ImageId, ct)
                ?? throw new NotFoundException(nameof(ProductImage), request.ImageId);

            string presignedUrl = await _readable.GetAccessUrlAsync(image.FileKey, ct);
            if (string.IsNullOrWhiteSpace(presignedUrl))
                throw new InvalidOperationException("Presigned url format is invalid");

            return presignedUrl;
        }
    }
}
