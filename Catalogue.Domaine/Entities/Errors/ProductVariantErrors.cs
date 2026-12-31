using Catalogue.Domaine.Enums;

namespace Catalogue.Domaine.Entities.Errors
{
    public static class ProductVariantErrors
    {
        public static readonly Error ProductIdEmpty =
            new("ProductVariant.ProductId.Empty", "ProductId cannot be empty", ErrorType.Validation);

        public static readonly Error PriceRequired =
            new("ProductVariant.Price.Required", "Price cannot be null", ErrorType.Validation);

        public static readonly Error SkuRequired =
            new("ProductVariant.Sku.Required", "SKU cannot be null", ErrorType.Validation);

        public static Error InvalidInput(string message) =>
            new("ProductVariant.Input.Invalid", message, ErrorType.Validation);

        public static Error SkuConflict(string sku, Guid productId) =>
            new("ProductVariant.Sku.Conflict", $"Variant with SKU {sku} already exists in product with id {productId}", ErrorType.Conflict);
    }
}
