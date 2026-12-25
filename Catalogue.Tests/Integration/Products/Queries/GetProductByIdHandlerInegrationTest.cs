using Catalogue.Application.Products.Queries.GetProductById;
using Catalogue.Domaine.Entities;
using Catalogue.Infrastructure.Persistence.Queries;
using Catalogue.Tests.Infrastructure.Fixtures;

namespace Catalogue.Tests.Integration.Products.Queries
{
    public class GetProductByIdHandlerInegrationTest : IClassFixture<CatalogueDatabaseFixture>
    {
        private readonly CatalogueDatabaseFixture _fixture;

        public GetProductByIdHandlerInegrationTest(CatalogueDatabaseFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task GetProducByIdHandler_Intergation_Test()
        {
            var contexts = await _fixture.CreateSharedTransactionAsync();
            await using var context = contexts.context1;
            await using var context2 = contexts.context2;
            await using var transaction = contexts.transaction;
            CancellationToken ct = CancellationToken.None;

            var companyResult = Company.Create("Razor");
            var company = companyResult.Value!;
            var productResult = Product.Create(company.Id, "Razor Mouse", "Description", Guid.NewGuid());
            var product = productResult.Value!;

            var query = new GetProductByIdQuery(product.Id);
            var handler = new GetProductByIdHandler(new ProductQueries(context2));

            context.Companies.Add(company);
            context.Products.Add(product);
            await context.SaveChangesAsync(ct);

            var result = await handler.Handle(query, ct);

            Assert.True(result.IsSuccess);
            var dto = result.Value!;
            Assert.Equal(product.Id, dto.Id);
            Assert.Equal(product.CompanyId, dto.CompanyId);
            Assert.Equal(product.Name, dto.Name);
            Assert.Equal(product.Status.ToString(), dto.Status);

            await transaction.RollbackAsync(ct);
        }

        [Fact]
        public async Task Should_Throw_Exception_If_Product_NotFound_GetProducByIdHandler_Intergation_Test()
        {
            var contexts = await _fixture.CreateSharedTransactionAsync();
            await using var context = contexts.context1;
            await using var context2 = contexts.context2;
            await using var transaction = contexts.transaction;
            CancellationToken ct = CancellationToken.None;
            var query = new GetProductByIdQuery(Guid.NewGuid());
            var handler = new GetProductByIdHandler(new ProductQueries(context2));

            var result = await handler.Handle(query, ct);

            Assert.True(result.IsFailure);
            Assert.Equal("Product.NotFound", result.Error.Code);

            await transaction.RollbackAsync(ct);
        }
    }
}
