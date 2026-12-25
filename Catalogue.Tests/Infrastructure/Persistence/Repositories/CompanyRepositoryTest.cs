using Catalogue.Domaine.Entities;
using Catalogue.Infrastructure.Persistence;
using Catalogue.Infrastructure.Persistence.Repositories;
using Catalogue.Tests.Infrastructure.Fixtures;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Catalogue.Tests.Infrastructure.Persistence.Repositories
{
    public class CompanyRepositoryTest : IClassFixture<CatalogueDatabaseFixture>
    {
        private readonly CatalogueDatabaseFixture _fixture;

        public CompanyRepositoryTest(CatalogueDatabaseFixture fixture)
        {
            _fixture = fixture;
        }

        [Fact]
        public async Task Verify_If_Company_Exists()
        {
            var contexts = await _fixture.CreateSharedTransactionAsync();
            await using var context = contexts.context1;
            await using var context2 = contexts.context2;
            await using var transaction = contexts.transaction;
            CancellationToken ct = CancellationToken.None;

            var companyResult = Company.Create("Microsoft");
            var company = companyResult.Value!;

            context.Companies.Add(company);
            await context.SaveChangesAsync();
            await context.SaveChangesAsync();

            var companyRepository = new CompanyRepository(context2);
            var existsCompany = await companyRepository.ExistsAsync(company.Id, CancellationToken.None);

            Assert.True(existsCompany);

            await transaction.RollbackAsync();
        }

        [Fact]
        public async Task Verify_If_Company_Doesnt_Exists()
        {
            await using var context = _fixture.CreateDbContext();

            var companyRepository = new CompanyRepository(context);
            var existsCompany = await companyRepository.ExistsAsync(Guid.NewGuid(), CancellationToken.None);

            Assert.False(existsCompany);
        }
    }
}
