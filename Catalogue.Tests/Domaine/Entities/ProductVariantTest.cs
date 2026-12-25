using Catalogue.Domaine.Entities;
using Catalogue.Domaine.Entities.ValueObjects;

namespace Catalogue.Tests.Domaine.Entities
{
    public class ProductVariantTest
    {
        [Fact]
        public void ProductVariant_Create_Valid_Test()
        {
            Money money = new Money(12m);
            Sku sku = new Sku("RAZOR-MOUSE-101");

            var result = ProductVariant.Create(Guid.NewGuid(), money, sku);

            Assert.True(result.IsSuccess);
            var productVariant = result.Value!;
            Assert.Equal(12m, productVariant.Price.Price);
            Assert.Equal("RAZOR-MOUSE-101", productVariant.SKU.SKU);
        }

        [Fact]
        public void Should_Fail_If_ProductId_Is_Empty_Test()
        {
            Money money = new Money(12m);
            Sku sku = new Sku("RAZOR-MOUSE-101");

            var result = ProductVariant.Create(Guid.Empty, money, sku);

            Assert.True(result.IsFailure);
            Assert.Equal("ProductVariant.ProductId.Empty", result.Error.Code);
        }

        [Fact]
        public void Should_Fail_If_Price_Is_Null_Test()
        {
            Sku sku = new Sku("RAZOR-MOUSE-101");

            var result = ProductVariant.Create(Guid.NewGuid(), null!, sku);

            Assert.True(result.IsFailure);
            Assert.Equal("ProductVariant.Price.Required", result.Error.Code);
        }

        [Fact]
        public void Should_Sku_Be_Normalized_Test()
        {
            Money money = new Money(12m);
            Sku sku = new Sku("razor-mouse-101    ");

            var result = ProductVariant.Create(Guid.NewGuid(), money, sku);

            Assert.True(result.IsSuccess);
            Assert.Equal("RAZOR-MOUSE-101", result.Value!.SKU.SKU);
        }

        [Fact]
        public void Should_Fail_If_Sku_Is_Null_Test()
        {
            Money money = new Money(12m);

            var result = ProductVariant.Create(Guid.NewGuid(), money, null!);

            Assert.True(result.IsFailure);
            Assert.Equal("ProductVariant.Sku.Required", result.Error.Code);
        }
    }
}
