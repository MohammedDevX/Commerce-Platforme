using Catalogue.Application.Common.Abstractions.Persistence.Queries;
using Catalogue.Application.Common.Abstractions.Storage;
using Catalogue.Application.Common.Results;
using Catalogue.Domaine.Common.Results;

namespace Catalogue.Application.Products.Queries.ProductImage.GetProductImage
{
    public class GetProductImageByIdHandler(
        IProductImageQuery productImageQuery,
        IReadable readable
    )
    {
        public async Task<Result<string>> HandleAsync(GetProductImageByIdRequest request, CancellationToken ct)
        {
            var image = await productImageQuery.GetByIdAsync(request.ImageId, ct);
            if (image is null)
                return Result<string>.Fail(ApplicationErrors.NotFound("ProductImage", request.ImageId));

            string presignedUrl = await readable.GetAccessUrlAsync(image.FileKey, ct);
            if (string.IsNullOrWhiteSpace(presignedUrl))
                return Result<string>.Fail(
                    ApplicationErrors.Validation("ProductImage.PresignedUrl.Invalid", "Presigned url format is invalid"));

            return Result<string>.Success(presignedUrl);
        }
    }
}
