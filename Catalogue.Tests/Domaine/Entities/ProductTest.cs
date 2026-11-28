using Catalogue.Domaine.Entities;
using Catalogue.Domaine.Entities.ValueObjects;
using Catalogue.Domaine.Enums;
using Catalogue.Tests.Integration.ProductVariants;
using System.Linq;

namespace Catalogue.Tests.Domaine.Entities
{
    public class ProductTest
    {
        private static readonly Guid ValidCompanyId = Guid.NewGuid();
        private static readonly Guid ValidBrandId = Guid.NewGuid();
        private const string ValidDescription = "Valid Product Description";

        [Fact]
        public void Constructor_WithValidData_InitializesProduct()
        {
            Product product = new(ValidCompanyId, "Razor mouse", ValidDescription, ValidBrandId);
            Assert.Equal("Razor mouse", product.Name);
            Assert.Equal(ValidDescription, product.Description);
            Assert.Equal(ValidCompanyId, product.CompanyId);
            Assert.Equal(ValidBrandId, product.BrandId);
        }

        [Fact]
        public void Should_PoroductName_Be_Normalized_Test()
        {
            string productName = " Razor Mouse ";
            Assert.Equal("Razor Mouse", new Product(ValidCompanyId, productName, ValidDescription, ValidBrandId).Name);
        }

        [Fact]
        public void Should_Throw_Exception_If_CompanyId_Is_Null_Test()
        {
            Assert.Throws<ArgumentException>(() => new Product(Guid.Empty, "Razor Mouse", ValidDescription, ValidBrandId));
        }

        [Fact]
        public void Should_Throw_Exception_If_BrandId_Is_Null_Test()
        {
            Assert.Throws<ArgumentException>(() => new Product(ValidCompanyId, "Razor Mouse", ValidDescription, Guid.Empty));
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        [InlineData("     ")]
        public void Should_Poroduct_Name_Dont_Be_Null_Empty_Or_Contain_Only_Spaces_Test(string productName)
        {
            Assert.Throws<ArgumentException>(() => new Product(ValidCompanyId, productName, ValidDescription, ValidBrandId));
        }

        [Theory]
        [InlineData("")]
        [InlineData(null)]
        [InlineData("     ")]
        public void Should_Throw_Exception_If_Description_Is_Null_Empty_Or_Whitespace(string description)
        {
            Assert.Throws<ArgumentException>(() => new Product(ValidCompanyId, "Razor Mouse", description, ValidBrandId));
        }

        [Fact]
        public void Should_Product_Add_Variant_Test()
        {
            Product product = new(ValidCompanyId, "Razor Mouse", ValidDescription, ValidBrandId);
            Sku sku = new("RAZOR-101");
            product.AddProductVariant(new Money(140m), sku);
            Assert.Single(product.ProductVariants);
            Assert.True(product.ProductVariants?.Any(p => p.SKU.SKU == "RAZOR-101"));
        }

        [Fact]
        public void Activate_ProductSatatus_Test()
        {
            Product product = new(ValidCompanyId, "Razor Mouse", ValidDescription, ValidBrandId);
            product.DesactivateProduct();
            product.ActivateProduct();

            Assert.Equal(ProductStatus.Activate, product.Status);
        }

        [Fact]
        public void Desactivate_ProductSatatus_Test()
        {
            Product product = new(ValidCompanyId, "Razor Mouse", ValidDescription, ValidBrandId);
            product.DesactivateProduct();

            Assert.Equal(ProductStatus.Inactivate, product.Status);
        }

        [Fact]
        public void Should_Throw_Exception_If_Product_IsActivate_And_Call_ActivateProduct()
        {
            Product product = new(ValidCompanyId, "Razor Mouse", ValidDescription, ValidBrandId);
            Assert.Throws<InvalidOperationException>(() => product.ActivateProduct());
        }

        [Fact]
        public void Should_Throw_Exception_If_Product_IsDesactivate_And_Call_DesactivateProduct()
        {
            Product product = new(ValidCompanyId, "Razor Mouse", ValidDescription, ValidBrandId);
            product.DesactivateProduct();
            Assert.Throws<InvalidOperationException>(() => product.DesactivateProduct());
        }

        [Fact]
        public void Should_Throw_Exception_If_Product_Is_Inactivate_Whene_Try_To_AddVariant()
        {
            var company = new Company("Razor");
            var product = new Product(company.Id, "Razor Mouse", ValidDescription, ValidBrandId);
            Money money = new(120m);
            Sku sku = new("razor-mouse-101");

            product.DesactivateProduct();

            Assert.Throws<InvalidOperationException>(() => product.AddProductVariant(money, sku));
            Assert.Empty(product.ProductVariants);
        }
    }
}
