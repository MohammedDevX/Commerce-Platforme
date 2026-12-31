namespace Catalogue.Domaine.Entities.Errors
{
    public static class ProductVariantErrors
    {
        public static readonly Error ProductIdEmpty =
            new("ProductVariant.ProductId.Empty", "ProductId cannot be empty");

        public static readonly Error PriceRequired =
            new("ProductVariant.Price.Required", "Price cannot be null");

        public static readonly Error SkuRequired =
            new("ProductVariant.Sku.Required", "SKU cannot be null");

        public static readonly Error InvalidInput =
            new("ProductVariant.Input.Invalid", "Product variant input is invalid");

        public static readonly Error SkuConflict =
            new("ProductVariant.Sku.Conflict", "Variant SKU already exists for this product");
    }
}
