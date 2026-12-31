using Catalogue.Domaine.Enums;

namespace Catalogue.Domaine.Entities.Errors
{
    public static class ProductImageErrors
    {
        public static Error NotFound(Guid imageId) =>
            new("ProductImage.NotFound", $"Product image with id '{imageId}' was not found", ErrorType.NotFound);

        public static readonly Error ProductIdEmpty =
            new("ProductImage.ProductId.Empty", "ProductId is required", ErrorType.Validation);

        public static readonly Error FileKeyRequired =
            new("ProductImage.FileKey.Required", "File key is required", ErrorType.Validation);

        public static readonly Error ContentTypeRequired =
            new("ProductImage.ContentType.Required", "Content type is required", ErrorType.Validation);

        public static readonly Error InvalidSize =
            new("ProductImage.Size.Invalid", "Size must be greater than zero", ErrorType.Validation);

        public static Error PrimaryCannotBeDeleted(Guid imageId) =>
            new("ProductImage.PrimaryCannotBeDeleted", $"You can't delete primary image with id : {imageId}", ErrorType.Conflict);
    }
}
