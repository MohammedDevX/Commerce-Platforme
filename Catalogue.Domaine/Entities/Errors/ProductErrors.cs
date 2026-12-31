namespace Catalogue.Domaine.Entities.Errors
{
    public static class ProductErrors
    {
        public static readonly Error NotFound =
            new("Product.NotFound", "Product not found");

        public static readonly Error CompanyIdEmpty =
            new("Product.CompanyId.Empty", "CompanyId cannot be empty");

        public static readonly Error BrandIdEmpty =
            new("Product.BrandId.Empty", "BrandId cannot be empty");

        public static readonly Error NameRequired =
            new("Product.Name.Required", "Product Name cannot be empty, null or contain only spaces");

        public static readonly Error DescriptionRequired =
            new("Product.Description.Required", "Description cannot be empty, null or contain only spaces");

        public static readonly Error AlreadyActivated =
            new("Product.AlreadyActivated", "The product is already activated");

        public static readonly Error AlreadyInactive =
            new("Product.AlreadyInactive", "The product is already inactive");

        public static readonly Error Inactive =
            new("Product.Inactive", "Cannot add variant to an inactive product");

        public static readonly Error MaxImagesReached =
            new("Product.Images.MaxReached", "Product cannot have more than 5 images");
    }
}
