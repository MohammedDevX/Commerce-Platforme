using Catalogue.Domaine.Common.Results;
using Catalogue.Domaine.Enums;

namespace Catalogue.Domaine.Entities
{
    public class Company
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public CompanyStatus Status { get; private set; }
        public IReadOnlyList<Product> Products { get; private set; } = new List<Product>();

        // Empty ctor for EF 
        private Company()
        {
        }

        private Company(string companyName)
        {
            Id = Guid.NewGuid();
            Name = companyName.Trim();
            Status = CompanyStatus.Active;
        }

        public static Result<Company> Create(string companyName)
        {
            var nameValidation = ValidateName(companyName);
            if (nameValidation.IsFailure)
                return Result<Company>.Fail(nameValidation.Error);

            return Result<Company>.Success(new Company(companyName));
        }

        public Result Rename(string name)
        {
            var nameValidation = ValidateName(name);
            if (nameValidation.IsFailure)
                return nameValidation;

            Name = name.Trim();
            return Result.Success();
        }

        public Result Activate()
        {
            if (Status is CompanyStatus.Active)
                return Result.Fail(new Error("Company.AlreadyActivated", "The company is already activated"));

            Status = CompanyStatus.Active;
            return Result.Success();
        }

        public Result Deactivate()
        {
            if (Status is CompanyStatus.Inactive)
                return Result.Fail(new Error("Company.AlreadyDeactivated", "The company is already deactivated"));

            Status = CompanyStatus.Inactive;
            return Result.Success();
        }

        private static Result ValidateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return Result.Fail(new Error("Company.Name.Required", "Company Name cannot be empty, null or contain only spaces"));

            return Result.Success();
        }
    }
}
