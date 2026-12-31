using Catalogue.Domaine.Common.Results;
using Catalogue.Domaine.Enums;

namespace Catalogue.Application.Common.Errors
{
    public static class ProductImageErrors
    {
        public static readonly Error UnsupportedExtension =
            new("ProductImage.Extension.Unsupported", "The current extension does not have a validated signature", ErrorType.Validation);

        public static Error InvalidImage(string message) =>
            new("ProductImage.Validation.Invalid", message, ErrorType.Validation);

        public static readonly Error InvalidPresignedUrl =
            new("ProductImage.PresignedUrl.Invalid", "Presigned url format is invalid", ErrorType.Validation);
    }
}
