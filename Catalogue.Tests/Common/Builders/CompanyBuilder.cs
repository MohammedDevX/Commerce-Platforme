using Catalogue.Domaine.Entities;

namespace Catalogue.Tests.Common.Builders
{
    public class CompanyBuilder
    {
        private string _Name = "Razor";

        public CompanyBuilder WithName(string name)
        {
            _Name = name;
            return this;
        }

        public Company Build()
        {
            var result = Company.Create(_Name);
            if (result.IsFailure)
                throw new InvalidOperationException(result.Error.Message);

            return result.Value!;
        }
    }
}
