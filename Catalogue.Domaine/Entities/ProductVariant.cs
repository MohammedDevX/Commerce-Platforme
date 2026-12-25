using Catalogue.Domaine.Common.Results;
using Catalogue.Domaine.Entities.ValueObjects;
using Catalogue.Domaine.Enums;

namespace Catalogue.Domaine.Entities
{
    public class ProductVariant
    {
        public Guid Id { get; private set; }
        public Guid ProductId { get; private set; }
        public Money Price { get; private set; } = null!;
        public Sku SKU { get; private set; } = null!;
        public ProductStatus Status { get; private set; } = ProductStatus.Activate;
        public Product Product { get; private set; } = null!;

        private ProductVariant()
        {
        }

        private ProductVariant(Guid productId, Money price, Sku sku)
        {
            Id = Guid.NewGuid();
            ProductId = productId;
            Price = price;
            SKU = sku;
        }

        public static Result<ProductVariant> Create(Guid productId, Money price, Sku sku)
        {
            if (productId == Guid.Empty)
                return Result<ProductVariant>.Fail(new Error("ProductVariant.ProductId.Empty", "ProductId cannot be empty"));

            if (price is null)
                return Result<ProductVariant>.Fail(new Error("ProductVariant.Price.Required", "Price cannot be null"));

            if (sku is null)
                return Result<ProductVariant>.Fail(new Error("ProductVariant.Sku.Required", "SKU cannot be null"));

            return Result<ProductVariant>.Success(new ProductVariant(productId, price, sku));
        }
    }
}
