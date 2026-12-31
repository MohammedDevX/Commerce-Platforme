using Catalogue.Domaine.Enums;

namespace Catalogue.Domaine.Entities.Errors
{
    public static class ProductErrors
    {
        public static Error NotFound(Guid id) =>
            new("Product.NotFound", $"Product with key {id} not found", ErrorType.NotFound);

        public static readonly Error CompanyIdEmpty =
            new("Product.CompanyId.Empty", "CompanyId cannot be empty", ErrorType.Validation);

        public static readonly Error BrandIdEmpty =
            new("Product.BrandId.Empty", "BrandId cannot be empty", ErrorType.Validation);

        public static readonly Error NameRequired =
            new("Product.Name.Required", "Product Name cannot be empty, null or contain only spaces", ErrorType.Validation);

        public static readonly Error DescriptionRequired =
            new("Product.Description.Required", "Description cannot be empty, null or contain only spaces", ErrorType.Validation);

        public static readonly Error AlreadyActivated =
            new("Product.AlreadyActivated", "The product is already activated", ErrorType.Conflict);

        public static readonly Error AlreadyInactive =
            new("Product.AlreadyInactive", "The product is already inactive", ErrorType.Conflict);

        public static readonly Error Inactive =
            new("Product.Inactive", "Cannot add variant to an inactive product", ErrorType.Conflict);

        public static readonly Error MaxImagesReached =
            new("Product.Images.MaxReached", "Product cannot have more than 5 images", ErrorType.Conflict);
    }
}
