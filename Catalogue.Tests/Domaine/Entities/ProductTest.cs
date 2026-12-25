using Catalogue.Domaine.Entities;
using Catalogue.Domaine.Entities.ValueObjects;
using Catalogue.Domaine.Enums;
using System.Linq;

namespace Catalogue.Tests.Domaine.Entities
{
    public class ProductTest
    {
        private static readonly Guid ValidCompanyId = Guid.NewGuid();
        private static readonly Guid ValidBrandId = Guid.NewGuid();
        private const string ValidDescription = "Valid Product Description";

        [Fact]
        public void Create_WithValidData_InitializesProduct()
        {
            var result = Product.Create(ValidCompanyId, "Razor mouse", ValidDescription, ValidBrandId);

            Assert.True(result.IsSuccess);
            var product = result.Value!;
            Assert.Equal("Razor mouse", product.Name);
            Assert.Equal(ValidDescription, product.Description);
            Assert.Equal(ValidCompanyId, product.CompanyId);
            Assert.Equal(ValidBrandId, product.BrandId);
        }

        [Fact]
        public void Should_ProductName_Be_Normalized_Test()
        {
            string productName = " Razor Mouse ";

            var result = Product.Create(ValidCompanyId, productName, ValidDescription, ValidBrandId);

            Assert.True(result.IsSuccess);
            Assert.Equal("Razor Mouse", result.Value!.Name);
        }

        [Fact]
        public void Should_Fail_If_CompanyId_Is_Empty_Test()
        {
            var result = Product.Create(Guid.Empty, "Razor Mouse", ValidDescription, ValidBrandId);

            Assert.True(result.IsFailure);
            Assert.Equal("Product.CompanyId.Empty", result.Error.Code);
        }

        [Fact]
        public void Should_Fail_If_BrandId_Is_Empty_Test()
        {
            var result = Product.Create(ValidCompanyId, "Razor Mouse", ValidDescription, Guid.Empty);

            Assert.True(result.IsFailure);
            Assert.Equal("Product.BrandId.Empty", result.Error.Code);
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        [InlineData("     ")]
        public void Should_Product_Name_Not_Be_Null_Empty_Or_Contain_Only_Spaces_Test(string productName)
        {
            var result = Product.Create(ValidCompanyId, productName, ValidDescription, ValidBrandId);

            Assert.True(result.IsFailure);
            Assert.Equal("Product.Name.Required", result.Error.Code);
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        [InlineData("     ")]
        public void Should_Fail_If_Description_Is_Null_Empty_Or_Whitespace(string description)
        {
            var result = Product.Create(ValidCompanyId, "Razor Mouse", description, ValidBrandId);

            Assert.True(result.IsFailure);
            Assert.Equal("Product.Description.Required", result.Error.Code);
        }

        [Fact]
        public void Should_Product_Add_Variant_Test()
        {
            var product = Product.Create(ValidCompanyId, "Razor Mouse", ValidDescription, ValidBrandId).Value!;
            Sku sku = new("RAZOR-101");

            var result = product.AddProductVariant(new Money(140m), sku);

            Assert.True(result.IsSuccess);
            Assert.Single(product.ProductVariants);
            Assert.True(product.ProductVariants?.Any(p => p.SKU.SKU == "RAZOR-101"));
        }

        [Fact]
        public void Activate_ProductStatus_Test()
        {
            var product = Product.Create(ValidCompanyId, "Razor Mouse", ValidDescription, ValidBrandId).Value!;
            product.DesactivateProduct();

            var result = product.ActivateProduct();

            Assert.True(result.IsSuccess);
            Assert.Equal(ProductStatus.Activate, product.Status);
        }

        [Fact]
        public void Desactivate_ProductStatus_Test()
        {
            var product = Product.Create(ValidCompanyId, "Razor Mouse", ValidDescription, ValidBrandId).Value!;

            var result = product.DesactivateProduct();

            Assert.True(result.IsSuccess);
            Assert.Equal(ProductStatus.Inactivate, product.Status);
        }

        [Fact]
        public void Should_Fail_If_Product_IsActivate_And_Call_ActivateProduct()
        {
            var product = Product.Create(ValidCompanyId, "Razor Mouse", ValidDescription, ValidBrandId).Value!;

            var result = product.ActivateProduct();

            Assert.True(result.IsFailure);
            Assert.Equal("Product.AlreadyActivated", result.Error.Code);
        }

        [Fact]
        public void Should_Fail_If_Product_IsDesactivate_And_Call_DesactivateProduct()
        {
            var product = Product.Create(ValidCompanyId, "Razor Mouse", ValidDescription, ValidBrandId).Value!;
            product.DesactivateProduct();

            var result = product.DesactivateProduct();

            Assert.True(result.IsFailure);
            Assert.Equal("Product.AlreadyInactive", result.Error.Code);
        }

        [Fact]
        public void Should_Fail_If_Product_Is_Inactive_When_Try_To_AddVariant()
        {
            var companyResult = Company.Create("Razor");
            var company = companyResult.Value!;
            var product = Product.Create(company.Id, "Razor Mouse", ValidDescription, ValidBrandId).Value!;
            Money money = new(120m);
            Sku sku = new("razor-mouse-101");

            product.DesactivateProduct();

            var result = product.AddProductVariant(money, sku);

            Assert.True(result.IsFailure);
            Assert.Equal("Product.Inactive", result.Error.Code);
            Assert.Empty(product.ProductVariants);
        }
    }
}
