using Catalogue.Application.Common.Abstractions.Persistence.Queries;
using Catalogue.Application.Common.Abstractions.Storage;
using Catalogue.Application.Common.Errors;
using Catalogue.Domaine.Common.Results;
using Catalogue.Domaine.Entities.Errors;
using AppProductImageErrors = Catalogue.Application.Common.Errors.ProductImageErrors;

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
                return Result<string>.Fail(Catalogue.Domaine.Entities.Errors.ProductImageErrors.NotFound(request.ImageId));

            string presignedUrl = await readable.GetAccessUrlAsync(image.FileKey, ct);
            if (string.IsNullOrWhiteSpace(presignedUrl))
                return Result<string>.Fail(AppProductImageErrors.InvalidPresignedUrl);

            return Result<string>.Success(presignedUrl);
        }
    }
}


