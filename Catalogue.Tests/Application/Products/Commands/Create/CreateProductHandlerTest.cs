using Catalogue.Application.Common.Abstractions.Persistence;
using Catalogue.Application.Common.Abstractions.Persistence.Repositories;
using Catalogue.Application.Products.Commands.Create;
using Catalogue.Domaine.Entities;
using Moq;

namespace Catalogue.Tests.Application.Products.Commands.Create
{
    public class CreateProductHandlerTest
    {
        private readonly Mock<IProductRepository> _productRepository = new();
        private readonly Mock<ICompanyRepository> _companyRepository = new();
        private readonly Mock<IUnitOfWork> _unitOfWork = new();
        private readonly CreateProductHandler _handler;

        public CreateProductHandlerTest()
        {
            _handler = new CreateProductHandler(_companyRepository.Object,
                _productRepository.Object,
                _unitOfWork.Object);
        }

        [Fact]
        public async Task Should_Return_Failure_If_Company_doesnt_Exists()
        {
            var companyId = Guid.NewGuid();
            var command = new CreateProductCommand(companyId, "Razor", "Description", Guid.NewGuid());
            _companyRepository
                .Setup(c => c.ExistsAsync(companyId, It.IsAny<CancellationToken>())).ReturnsAsync(false);

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.True(result.IsFailure);
            Assert.Equal("Company.NotFound", result.Error.Code);

            _productRepository.Verify(p => p.Add(It.IsAny<Product>()), Times.Never);
            _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task Handle_Company_Exists_And_AddProduct_And_SaveIt()
        {
            var companyId = Guid.NewGuid();
            string companyName = "Razor";
            var brandId = Guid.NewGuid();
            var command = new CreateProductCommand(companyId, companyName, "Description", brandId);

            _companyRepository
                .Setup(c => c.ExistsAsync(companyId, It.IsAny<CancellationToken>())).ReturnsAsync(true);

            var result = await _handler.Handle(command, CancellationToken.None);

            Assert.True(result.IsSuccess);
            Assert.Equal(companyName, result.Value!.Name);

            _productRepository
                .Verify(p => p.Add(It.Is<Product>(p => p.CompanyId == companyId && p.Name == companyName && p.BrandId == brandId)),
                Times.Once);

            _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
