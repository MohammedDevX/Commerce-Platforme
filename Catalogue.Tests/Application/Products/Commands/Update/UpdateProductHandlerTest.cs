using Catalogue.Application.Common.Abstractions.Persistence;
using Catalogue.Application.Common.Abstractions.Persistence.Repositories;
using Catalogue.Application.Products.Commands.Update;
using Catalogue.Domaine.Entities;
using Moq;

namespace Catalogue.Tests.Application.Products.Commands.Update
{
    public class UpdateProductHandlerTest
    {
        private readonly Mock<IProductRepository> _productRepository = new();
        private readonly Mock<ICompanyRepository> _companyRepository = new();
        private readonly Mock<IUnitOfWork> _unitOfWork = new();
        private readonly UpdateProductHandler _updateProductHandler;

        public UpdateProductHandlerTest()
        {
            _updateProductHandler = new UpdateProductHandler(_productRepository.Object, _unitOfWork.Object, _companyRepository.Object);
        }

        [Fact]
        public async Task Handle_Product_Exists_UpdateIt_And_SaveIt()
        {
            var companyResult = Company.Create("Razor");
            var company = companyResult.Value!;
            var productResult = Product.Create(company.Id, "Razor Mouse 101", "Description", Guid.NewGuid());
            var product = productResult.Value!;
            string updatedName = "Razor Mouse 201";
            var command = new UpdateProductCommand(product.Id, company.Id, updatedName, "Description updated", product.BrandId);

            _productRepository
                .Setup(p => p.GetProductByIdAsync(product.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(product);
            _companyRepository
                .Setup(c => c.GetCompanyByIdAsync(company.Id, It.IsAny<CancellationToken>()))
                .ReturnsAsync(company);

            var result = await _updateProductHandler.Handle(command, CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.Equal(updatedName, product.Name);
            Assert.Equal("Description updated", product.Description);

            _unitOfWork.Verify((u) => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }

        [Fact]
        public async Task Handle_Product_DoesntExists_Should_Return_Failure()
        {
            var command = new UpdateProductCommand(Guid.NewGuid(), Guid.NewGuid(), "Razor Mouse 201", "Description", Guid.NewGuid());

            _productRepository
                .Setup(p => p.GetProductByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync((Product)null!);

            var result = await _updateProductHandler.Handle(command, CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.Equal("Product.NotFound", result.Error.Code);

            _unitOfWork.Verify((u) => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }
    }
}
