using Catalogue.Application.Common.Abstractions.Persistence;
using Catalogue.Application.Common.Abstractions.Persistence.Repositories;
using Catalogue.Application.Common.Results;
using Catalogue.Domaine.Common.Results;
using Catalogue.Domaine.Entities.ValueObjects;

namespace Catalogue.Application.ProductVariants.Commands.Create
{
    public class CreateProductVariantHandler(
        IProductRepository productRepository,
        IProductVariantRepository productVariantRepository,
        IUnitOfWork unitOfWork)
    {
        private readonly IProductRepository _productRepository = productRepository;
        private readonly IProductVariantRepository _productVariantRepository = productVariantRepository;
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public async Task<Result> Handle(CreateProductVariantCommand command, CancellationToken ct)
        {
            Money price;
            Sku sku;
            try
            {
                price = new Money(command.Price);
                sku = new Sku(command.Sku);
            }
            catch (ArgumentException ex)
            {
                return Result.Fail(ApplicationErrors.Validation("ProductVariant.Input.Invalid", ex.Message));
            }

            // Here we fetched the product from DB without using AsNoTracking() because the product should
            // be tracked because he is the responsible of adding the variant in DB
            var product = await _productRepository.GetProductByIdAsync(command.ProductId, ct);
            if (product is null)
                return Result.Fail(ApplicationErrors.NotFound("Product", command.ProductId));

            var variantExisting = await _productVariantRepository.
                ExistsSkuForProductAsync(sku.SKU, product.Id, ct);

            if (variantExisting)
                return Result.Fail(ApplicationErrors.Conflict(
                    "ProductVariant.Sku.Conflict",
                    $"Variant with SKU {command.Sku} already exists in product with id {product.Id}"));

            var result = product.AddProductVariant(price, sku);
            if (result.IsFailure)
                return result;

            // Save the variant in DB
            await _unitOfWork.SaveChangesAsync(ct);

            return Result.Success();
        }
    }
}
