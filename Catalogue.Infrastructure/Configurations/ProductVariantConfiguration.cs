using Catalogue.Domaine.Entities;
using Catalogue.Domaine.Entities.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Catalogue.Infrastructure.Configurations
{
    public class ProductVariantConfiguration : IEntityTypeConfiguration<ProductVariant>
    {
        public void Configure(EntityTypeBuilder<ProductVariant> builder)
        {
            builder.HasKey(v => v.Id);
            /*
             * The default EF behavior of change tracker in EF to decide status object added or updated is the 
             * Id so by defaut the id is configured on ValueGeneratedOnAdd, thats meen the DB is the responsible
             * to fill the Id not the system, so whene the change tracked see the Variant contains an Id he think
             * thats the variant already existe in Db so whene we made _variants.Add(variant), he registers 
             * the variant as Updated status
             * Solution : To fix the probleme we should to notify the change tracked explisitly that the Id 
             * is generated in the systeme not in Db so the next time whene he sees variant with Id, he's going
             * to registers the variant as Add not Updated
             */
            builder.Property(v => v.Id).ValueGeneratedNever();
            builder.HasIndex(v => new { v.ProductId, v.SKU }).IsUnique();
            // Here we have Sku as Value object so EF cannot map it automaticly, so we use this method 
            // .HasConversion(1) sku => sku.Sku, 2) value => new Sku(value));
            // 1) Is how Ef map the data from Object to DB (create)
            // 2) Is how Ef map from DB to Object (read)
            builder.Property(v => v.SKU).IsRequired().HasMaxLength(50)
                .HasConversion(sku => sku.SKU, skuValue => new Sku(skuValue));
            builder.Property(v => v.Price).IsRequired()
                .HasPrecision(18, 2).
                HasConversion(price => price.Price, value => new Money(value));
            builder.Property(v => v.ProductId).IsRequired();
            builder.HasOne(v => v.Product).
                WithMany(p => p.ProductVariants).
                HasForeignKey(v => v.ProductId)
                .OnDelete(deleteBehavior: DeleteBehavior.Cascade);
        }
    }
}
