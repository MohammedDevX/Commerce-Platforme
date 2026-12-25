using Catalogue.Domaine.Common.Results;
using Catalogue.Domaine.Entities.ValueObjects;
using Catalogue.Domaine.Enums;

namespace Catalogue.Domaine.Entities
{
    public class Product
    {
        private const int MaxImages = 5;
        public Guid Id { get; private set; }
        public Guid CompanyId { get; private set; }
        public string Name { get; private set; } = string.Empty;
        public string Description { get; private set; } = null!;
        public Guid BrandId { get; private set; }
        public ProductStatus Status { get; private set; } = ProductStatus.Activate;
        public Company Company { get; private set; } = null!;
        private readonly List<ProductVariant> _variants = new();
        // This syntax is an explicit {get => return _variants;}
        /* 
         * And .AsReadOnly() wraps the original collection into a ReadOnlyCollection so if someone outside
         * the class tries to modify the collection, a NotSupportedException is thrown.
         */
        public IReadOnlyCollection<ProductVariant> ProductVariants => _variants.AsReadOnly();
        private readonly List<ProductImage> _images = [];
        public IReadOnlyCollection<ProductImage> ProductImages => _images.AsReadOnly();

        private Product()
        {
        }

        private Product(Guid companyId, string productName, string description, Guid brandId)
        {
            Id = Guid.NewGuid();
            CompanyId = companyId;
            Name = productName.Trim();
            Description = description.Trim();
            BrandId = brandId;
        }

        public static Result<Product> Create(Guid companyId, string productName, string description, Guid brandId)
        {
            if (companyId == Guid.Empty)
                return Result<Product>.Fail(new Error("Product.CompanyId.Empty", "CompanyId cannot be empty"));

            if (brandId == Guid.Empty)
                return Result<Product>.Fail(new Error("Product.BrandId.Empty", "BrandId cannot be empty"));

            var nameValidation = ValidateName(productName);
            if (nameValidation.IsFailure)
                return Result<Product>.Fail(nameValidation.Error);

            var descriptionValidation = ValidateDescription(description);
            if (descriptionValidation.IsFailure)
                return Result<Product>.Fail(descriptionValidation.Error);

            return Result<Product>.Success(new Product(companyId, productName, description, brandId));
        }

        public Result Update(Guid companyId, string name, string description, Guid brandId)
        {
            if (companyId == Guid.Empty)
                return Result.Fail(new Error("Product.CompanyId.Empty", "CompanyId is not valid"));

            if (brandId == Guid.Empty)
                return Result.Fail(new Error("Product.BrandId.Empty", "BrandId is not valid"));

            var nameValidation = ValidateName(name);
            if (nameValidation.IsFailure)
                return nameValidation;

            var descriptionValidation = ValidateDescription(description);
            if (descriptionValidation.IsFailure)
                return descriptionValidation;

            CompanyId = companyId;
            Name = name.Trim();
            Description = description.Trim();
            BrandId = brandId;

            return Result.Success();
        }

        public Result ActivateProduct()
        {
            if (Status is ProductStatus.Activate)
                return Result.Fail(new Error("Product.AlreadyActivated", "The product is already activated"));

            Status = ProductStatus.Activate;
            return Result.Success();
        }

        public Result DesactivateProduct()
        {
            if (Status is ProductStatus.Inactivate)
                return Result.Fail(new Error("Product.AlreadyInactive", "The product is already inactive"));

            Status = ProductStatus.Inactivate;
            return Result.Success();
        }

        public Result AddProductVariant(Money price, Sku sku)
        {
            if (Status is ProductStatus.Inactivate)
                return Result.Fail(new Error("Product.Inactive", "Cannot add variant to an inactive product"));

            var variantResult = ProductVariant.Create(Id, price, sku);
            if (variantResult.IsFailure)
                return Result.Fail(variantResult.Error);

            _variants.Add(variantResult.Value!);
            return Result.Success();
        }

        public Result AddImage(string fileKey, string type, long size)
        {
            if (_images.Count >= MaxImages)
                return Result.Fail(new Error("Product.Images.MaxReached", "Product cannot have more than 5 images"));

            bool isPrimary = !_images.Any(i => i.IsPrimary);
            var imageResult = ProductImage.Create(Id, fileKey, type, isPrimary, size);
            if (imageResult.IsFailure)
                return Result.Fail(imageResult.Error);

            _images.Add(imageResult.Value!);
            return Result.Success();
        }

        public Result SetPrimaryImage(Guid imageId)
        {
            var image = _images.SingleOrDefault(i => i.Id == imageId);
            if (image is null)
                return Result.Fail(new Error("ProductImage.NotFound", $"Product image with id '{imageId}' was not found"));

            if (image.IsPrimary)
                return Result.Success();

            foreach (var item in _images)
            {
                item.UnmarkAsPrimary();
            }

            image.MarkAsPrimary();
            return Result.Success();
        }

        public Result<string> RemoveImage(Guid imageId)
        {
            var image = _images.FirstOrDefault(i => i.Id == imageId);
            if (image is null)
                return Result<string>.Fail(new Error("ProductImage.NotFound", $"Product image with id '{imageId}' was not found"));

            if (image.IsPrimary)
                return Result<string>.Fail(new Error("ProductImage.PrimaryCannotBeDeleted", $"You can't delete primary image with id : {imageId}"));

            _images.Remove(image);
            return Result<string>.Success(image.FileKey);
        }

        private static Result ValidateName(string productName)
        {
            if (string.IsNullOrWhiteSpace(productName))
                return Result.Fail(new Error("Product.Name.Required", "Product Name cannot be empty, null or contain only spaces"));

            return Result.Success();
        }

        private static Result ValidateDescription(string description)
        {
            if (string.IsNullOrWhiteSpace(description))
                return Result.Fail(new Error("Product.Description.Required", "Description cannot be empty, null or contain only spaces"));

            return Result.Success();
        }
    }
}
