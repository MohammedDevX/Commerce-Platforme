using Catalogue.Application.Common.Abstractions.Persistence;
using Catalogue.Application.Common.Abstractions.Persistence.Repositories;
using Catalogue.Application.ProductVariants.Commands.Create;
using Catalogue.Domaine.Entities;
using Catalogue.Domaine.Entities.ValueObjects;
using Moq;

namespace Catalogue.Tests.Application.ProductVariants.Create
{
    public class CreateProductVariantHandlerTest
    {
        private readonly Mock<IProductRepository> _productRepository = new();
        private readonly Mock<IProductVariantRepository> _productVariantRepository = new();
        private readonly Mock<IUnitOfWork> _unitOfWork = new();
        private readonly CreateProductVariantHandler _handler;
        public CreateProductVariantHandlerTest()
        {
            _handler = new CreateProductVariantHandler(_productRepository.Object, _productVariantRepository.Object, _unitOfWork.Object);
        }

        [Fact]
        public async Task CreateProductVariant_Handle_Async()
        {
            var companyResult = Company.Create("Razor");
            Company company = companyResult.Value!;
            var productResult = Product.Create(company.Id, "Razor Mouse", "Description", Guid.NewGuid());
            Product product = productResult.Value!;
            Sku sku = new("razor_mouse_101");
            Money price = new(150m);
            CreateProductVariantCommand command = new(product.Id, price.Price, sku.SKU);

            _productRepository.Setup(p => p.GetProductByIdAsync(product.Id, It.IsAny<CancellationToken>())).ReturnsAsync(product);
            _productVariantRepository.Setup(v => v.ExistsSkuForProductAsync(sku.SKU, product.Id, It.IsAny<CancellationToken>())).ReturnsAsync(false);

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.Single(product.ProductVariants);
            Assert.Equal("RAZOR_MOUSE_101", product.ProductVariants.First().SKU.SKU);
            Assert.Equal(price.Price, product.ProductVariants.First().Price.Price);

            _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Should_Return_Failure_And_Dont_Add_Variant_If_Product_Doesnt_ExisteAsync()
        {
            var companyResult = Company.Create("Razor");
            Company company = companyResult.Value!;
            Sku sku = new("razor_mouse_101");
            Money price = new(150m);
            CreateProductVariantCommand command = new(Guid.NewGuid(), price.Price, sku.SKU);

            _productRepository.Setup(p => p.GetProductByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync((Product?)null);
            _productVariantRepository.Setup(v => v.ExistsSkuForProductAsync(sku.SKU, Guid.Empty, It.IsAny<CancellationToken>())).ReturnsAsync(false);

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.Equal("Product.NotFound", result.Error.Code);
            _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Should_Return_Failure_And_Dont_Add_Variant_If_Sku_Already_Existe_Async()
        {
            var companyResult = Company.Create("Razor");
            Company company = companyResult.Value!;
            var productResult = Product.Create(company.Id, "Razor Mouse", "Description", Guid.NewGuid());
            Product product = productResult.Value!;
            Sku sku = new("razor_mouse_101");
            Money price = new(150m);
            CreateProductVariantCommand command = new(product.Id, price.Price, sku.SKU);

            _productRepository.Setup(p => p.GetProductByIdAsync(product.Id, It.IsAny<CancellationToken>())).ReturnsAsync(product);
            _productVariantRepository.Setup(v => v.ExistsSkuForProductAsync(sku.SKU, product.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.Equal("ProductVariant.Sku.Conflict", result.Error.Code);
            Assert.Empty(product.ProductVariants);
            _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Should_Return_Failure_And_Dont_Add_Variant_If_Price_Is_Invalid_Async()
        {
            var companyResult = Company.Create("Razor");
            Company company = companyResult.Value!;
            var productResult = Product.Create(company.Id, "Razor Mouse", "Description", Guid.NewGuid());
            Product product = productResult.Value!;
            Sku sku = new("razor_mouse_101");
            CreateProductVariantCommand command = new(product.Id, -150m, sku.SKU);

            _productRepository.Setup(p => p.GetProductByIdAsync(product.Id, It.IsAny<CancellationToken>())).ReturnsAsync(product);
            _productVariantRepository.Setup(v => v.ExistsSkuForProductAsync(sku.SKU, product.Id, It.IsAny<CancellationToken>())).ReturnsAsync(false);

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.Equal("ProductVariant.Input.Invalid", result.Error.Code);
            Assert.Empty(product.ProductVariants);
            _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Should_Return_Failure_And_Dont_Add_Variant_If_Sku_Is_Invalid_Async()
        {
            var companyResult = Company.Create("Razor");
            Company company = companyResult.Value!;
            var productResult = Product.Create(company.Id, "Razor Mouse", "Description", Guid.NewGuid());
            Product product = productResult.Value!;
            Money price = new(140m);
            string sku = "razor*;:�  _mouse_101";
            CreateProductVariantCommand command = new(product.Id, price.Price, sku);

            _productRepository.Setup(p => p.GetProductByIdAsync(product.Id, It.IsAny<CancellationToken>())).ReturnsAsync(product);
            _productVariantRepository.Setup(v => v.ExistsSkuForProductAsync(sku, product.Id, It.IsAny<CancellationToken>())).ReturnsAsync(false);

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.Equal("ProductVariant.Input.Invalid", result.Error.Code);
            Assert.Empty(product.ProductVariants);
            _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
