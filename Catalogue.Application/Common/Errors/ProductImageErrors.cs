using Catalogue.Domaine.Common.Results;

namespace Catalogue.Application.Common.Errors
{
    public static class ProductImageErrors
    {
        public static readonly Error UnsupportedExtension =
            new("ProductImage.Extension.Unsupported", "The current extension does not have a validated signature");

        public static readonly Error InvalidImage =
            new("ProductImage.Validation.Invalid", "Product image is invalid");

        public static readonly Error InvalidPresignedUrl =
            new("ProductImage.PresignedUrl.Invalid", "Presigned url format is invalid");
    }
}
