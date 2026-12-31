using Catalogue.Domaine.Common.Results;
using Catalogue.Domaine.Entities.Errors;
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
                return Result<ProductVariant>.Fail(ProductVariantErrors.ProductIdEmpty);

            if (price is null)
                return Result<ProductVariant>.Fail(ProductVariantErrors.PriceRequired);

            if (sku is null)
                return Result<ProductVariant>.Fail(ProductVariantErrors.SkuRequired);

            return Result<ProductVariant>.Success(new ProductVariant(productId, price, sku));
        }
    }
}
