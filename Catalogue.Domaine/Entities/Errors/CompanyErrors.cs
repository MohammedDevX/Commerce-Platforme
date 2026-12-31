namespace Catalogue.Domaine.Entities.Errors
{
    public static class CompanyErrors
    {
        public static readonly Error NotFound =
            new("Company.NotFound", "Company not found");

        public static readonly Error NameRequired =
            new("Company.Name.Required", "Company Name cannot be empty, null or contain only spaces");

        public static readonly Error AlreadyActivated =
            new("Company.AlreadyActivated", "The company is already activated");

        public static readonly Error AlreadyDeactivated =
            new("Company.AlreadyDeactivated", "The company is already deactivated");
    }
}
