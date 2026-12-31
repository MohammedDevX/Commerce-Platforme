namespace Catalogue.Domaine.Entities.Errors
{
    public static class ProductImageErrors
    {
        public static readonly Error NotFound =
            new("ProductImage.NotFound", "Product image not found");

        public static readonly Error ProductIdEmpty =
            new("ProductImage.ProductId.Empty", "ProductId is required");

        public static readonly Error FileKeyRequired =
            new("ProductImage.FileKey.Required", "File key is required");

        public static readonly Error ContentTypeRequired =
            new("ProductImage.ContentType.Required", "Content type is required");

        public static readonly Error InvalidSize =
            new("ProductImage.Size.Invalid", "Size must be greater than zero");

        public static readonly Error PrimaryCannotBeDeleted =
            new("ProductImage.PrimaryCannotBeDeleted", "Primary image cannot be deleted");
    }
}
