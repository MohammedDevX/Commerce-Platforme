using Catalogue.Application.Products.Commands.Update;
using Catalogue.Domaine.Entities;
using Catalogue.Infrastructure.Persistence;
using Catalogue.Infrastructure.Persistence.Repositories;
using Catalogue.Tests.Infrastructure.Fixtures;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Catalogue.Tests.Integration.Products.Commands
{
    public class UpdateProductHandlerIntegrationTest : IClassFixture<CatalogueDatabaseFixture>
    {
        private readonly CatalogueDatabaseFixture _fixture;

        public UpdateProductHandlerIntegrationTest(CatalogueDatabaseFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task Update_Product_Handler_Test()
        {
            var ct = CancellationToken.None;
            await using var context = _fixture.CreateDbContext();
            await using var transaction = await context.Database.BeginTransactionAsync(ct);
            var companyResult = Company.Create("Razor");
            var company = companyResult.Value!;
            string oldName = "Razor Mouse 101";
            string updatedName = "Razor Mouse 201";
            var productResult = Product.Create(company.Id, oldName, "Description", Guid.NewGuid());
            var product = productResult.Value!;
            var command = new UpdateProductCommand(product.Id, company.Id, updatedName, "Description updated", product.BrandId);
            var handler = new UpdateProductHandler(new ProductRepository(context), new UnitOfWork(context), new CompanyRepository(context));

            context.Companies.Add(company);
            context.Products.Add(product);
            await context.SaveChangesAsync(ct);

            var result = await handler.Handle(command, ct);

            Assert.True(result.IsSuccess);

            var options = new DbContextOptionsBuilder<CatalogueDbContext>()
                .UseSqlServer(context.Database.GetDbConnection()).Options;

            await using var context2 = new CatalogueDbContext(options);
            await context2.Database.UseTransactionAsync(transaction.GetDbTransaction());

            var updatedProduct =  await new ProductRepository(context2).GetProductByIdAsync(product.Id, ct);

            Assert.NotNull(updatedProduct);
            Assert.Equal(updatedName, updatedProduct.Name);
            Assert.Equal("Description updated", updatedProduct.Description);

            await transaction.RollbackAsync(ct);
        }

        [Fact]
        public async Task Should_UpdateProductHandler_Throw_Exception_If_ProductNotFound()
        {
            await using var context = _fixture.CreateDbContext();
            var ct = CancellationToken.None;
            await using var transaction = await context.Database.BeginTransactionAsync(ct);

            var companyResult = Company.Create("Razor");
            var company = companyResult.Value!;
            string updatedName = "Razor Mouse 201";
            var command = new UpdateProductCommand(Guid.NewGuid(), company.Id, updatedName, "Description", Guid.NewGuid());
            var handler = new UpdateProductHandler(new ProductRepository(context), new UnitOfWork(context), new CompanyRepository(context));

            context.Companies.Add(company);
            await context.SaveChangesAsync(ct);

            var result = await handler.Handle(command, ct);

            Assert.True(result.IsFailure);
            Assert.Equal("Product.NotFound", result.Error.Code);

            await transaction.RollbackAsync(ct);
        }
    }
}
