using Catalogue.Domaine.Entities;
using Catalogue.Domaine.Entities.ValueObjects;

namespace Catalogue.Tests.Common.Builders
{
    public class ProductBuilder
    {
        private Guid _CompanyId = Guid.NewGuid();
        private string _Name = "Razor Mouse";
        private string _Description = "Default Product Description";
        private Guid _BrandId = Guid.NewGuid();
        private bool _InActive;
        // Tupled List
        private List<(string sku, decimal price)> _Variants = new();
        
        public ProductBuilder WithName(string name)
        {
            _Name = name;
            return this;
        }

        public ProductBuilder WithDescription(string description)
        {
            _Description = description;
            return this;
        }

        public ProductBuilder WithBrandId(Guid brandId)
        {
            _BrandId = brandId;
            return this;
        }

        public ProductBuilder WithCompanyId(Guid companyId)
        {
            _CompanyId = companyId;
            return this;
        }

        public ProductBuilder WithInactive(Guid companyId)
        {
            _InActive = true;
            return this;
        }

        public ProductBuilder WithVariant(string sku , decimal price)
        {
            _Variants.Add((sku, price));
            return this;
        }

        public Product Build()
        {
            var result = Product.Create(_CompanyId, _Name, _Description, _BrandId);
            if (result.IsFailure)
                throw new InvalidOperationException(result.Error.Message);

            var product = result.Value!;

            if (_Variants.Count > 0)
            {
                foreach (var item in _Variants)
                {
                    var variantResult = product.AddProductVariant(new Money(item.price), new Sku(item.sku));
                    if (variantResult.IsFailure)
                        throw new InvalidOperationException(variantResult.Error.Message);
                }
            }

            if (_InActive)
            {
                var deactivateResult = product.DesactivateProduct();
                if (deactivateResult.IsFailure)
                    throw new InvalidOperationException(deactivateResult.Error.Message);
            }

            return product;
        }
    }
}
