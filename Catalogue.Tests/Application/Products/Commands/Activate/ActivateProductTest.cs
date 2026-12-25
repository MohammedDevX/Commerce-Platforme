using Catalogue.Application.Common.Abstractions.Persistence;
using Catalogue.Application.Common.Abstractions.Persistence.Repositories;
using Catalogue.Application.Products.Commands.Activate;
using Catalogue.Domaine.Entities;
using Catalogue.Domaine.Enums;
using Moq;

namespace Catalogue.Tests.Application.Products.Commands.Activate
{
    public class ActivateProductTest
    {
        private readonly Mock<IProductRepository> _productRepository = new();
        private readonly Mock<IUnitOfWork> _unitOfWork = new();
        private readonly ActivateProductHandler _activateProductHandler;

        public ActivateProductTest() => _activateProductHandler = new ActivateProductHandler(
            _productRepository.Object,
            _unitOfWork.Object);

        [Fact]
        public async Task ActivateProductHandler_Test()
        {
            var productResult = Product.Create(Guid.NewGuid(), "Razor", "Description", Guid.NewGuid());
            var product = productResult.Value!;
            product.DesactivateProduct();
            var command = new ActivateProductCommand(product.Id);

            _productRepository
                .Setup((pr) => pr.GetProductByIdAsync(product.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(product);

            var result = await _activateProductHandler.Handle(command, CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.Equal(ProductStatus.Activate, product.Status);

            _unitOfWork.Verify((u) => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Should_Return_Failure_If_Product_NotFound_And_Dont_ActivateProduct()
        {
            var productResult = Product.Create(Guid.NewGuid(), "Razor Mouse", "Description", Guid.NewGuid());
            var product = productResult.Value!;
            product.DesactivateProduct();
            var command = new ActivateProductCommand(product.Id);

            _productRepository
                .Setup((pr) => pr.GetProductByIdAsync(product.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Product)null!);

            var result = await _activateProductHandler.Handle(command, CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.Equal("Product.NotFound", result.Error.Code);
            Assert.Equal(ProductStatus.Inactivate, product.Status);

            _unitOfWork.Verify((u) => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
