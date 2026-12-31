using Catalogue.Domaine.Common.Results;
using Catalogue.Domaine.Entities.Errors;

namespace Catalogue.Domaine.Entities
{
    public class ProductImage
    {
        public Guid Id { get; private set; }
        public Guid ProductId { get; private set; }
        public string FileKey { get; private set; } = null!;
        public string ContentType { get; private set; } = null!;
        public long Size { get; private set; }
        public bool IsPrimary { get; private set; }
        public Product Product { get; private set; } = null!;

        private ProductImage()
        {
        }

        private ProductImage(Guid productId, string fileKey, string contentType, bool isPrimary, long size)
        {
            Id = Guid.NewGuid();
            ProductId = productId;
            FileKey = fileKey;
            ContentType = contentType;
            Size = size;
            IsPrimary = isPrimary;
        }

        public static Result<ProductImage> Create(Guid productId, string fileKey, string contentType, bool isPrimary, long size)
        {
            if (productId == Guid.Empty)
                return Result<ProductImage>.Fail(ProductImageErrors.ProductIdEmpty);

            if (string.IsNullOrWhiteSpace(fileKey))
                return Result<ProductImage>.Fail(ProductImageErrors.FileKeyRequired);

            if (string.IsNullOrWhiteSpace(contentType))
                return Result<ProductImage>.Fail(ProductImageErrors.ContentTypeRequired);

            if (size <= 0)
                return Result<ProductImage>.Fail(ProductImageErrors.InvalidSize);

            return Result<ProductImage>.Success(new ProductImage(productId, fileKey, contentType, isPrimary, size));
        }

        internal void MarkAsPrimary() => IsPrimary = true;
        internal void UnmarkAsPrimary() => IsPrimary = false;

    }
}
