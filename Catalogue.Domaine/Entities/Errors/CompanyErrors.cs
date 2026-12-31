using Catalogue.Domaine.Enums;

namespace Catalogue.Domaine.Entities.Errors
{
    public static class CompanyErrors
    {
        public static Error NotFound(Guid id) =>
            new("Company.NotFound", $"Company with key {id} not found", ErrorType.NotFound);

        public static readonly Error NameRequired =
            new("Company.Name.Required", "Company Name cannot be empty, null or contain only spaces",
                ErrorType.Validation);

        public static readonly Error AlreadyActivated =
            new("Company.AlreadyActivated", "The company is already activated", ErrorType.Conflict);

        public static readonly Error AlreadyDeactivated =
            new("Company.AlreadyDeactivated", "The company is already deactivated", ErrorType.Conflict);
    }
}
