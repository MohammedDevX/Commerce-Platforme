using Catalogue.Domaine.Common.Results;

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
                return Result<ProductImage>.Fail(new Error("ProductImage.ProductId.Empty", "ProductId is required"));

            if (string.IsNullOrWhiteSpace(fileKey))
                return Result<ProductImage>.Fail(new Error("ProductImage.FileKey.Required", "File key is required"));

            if (string.IsNullOrWhiteSpace(contentType))
                return Result<ProductImage>.Fail(new Error("ProductImage.ContentType.Required", "Content type is required"));

            if (size <= 0)
                return Result<ProductImage>.Fail(new Error("ProductImage.Size.Invalid", "Size must be greater than zero"));

            return Result<ProductImage>.Success(new ProductImage(productId, fileKey, contentType, isPrimary, size));
        }

        internal void MarkAsPrimary() => IsPrimary = true;
        internal void UnmarkAsPrimary() => IsPrimary = false;

    }
}
