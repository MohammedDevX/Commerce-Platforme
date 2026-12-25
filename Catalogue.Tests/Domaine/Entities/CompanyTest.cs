using Catalogue.Domaine.Entities;

namespace Catalogue.Tests.Domaine.Entities
{
    public class CompanyTest
    {
        [Fact]
        public void Company_Name_Validation_Test()
        {
            var result = Company.Create("Facebook");

            Assert.True(result.IsSuccess);
            Assert.Equal("Facebook", result.Value!.Name);
        }

        [Fact]
        public void Should_Company_Name_Doesnt_Contain_Spaces_Test()
        {
            var result = Company.Create(" Facebook ");

            Assert.True(result.IsSuccess);
            Assert.Equal("Facebook", result.Value!.Name);
        }

        [Theory]
        [InlineData("    ")]
        [InlineData(null)]
        [InlineData("")]
        public void Should_Fail_If_Company_Name_Contain_Only_Spaces_Or_Is_Empty_Or_Is_Null_Test(string name)
        {
            var result = Company.Create(name);

            Assert.True(result.IsFailure);
            Assert.Equal("Company.Name.Required", result.Error.Code);
        }
    }
}
