using Catalogue.Domaine.Entities;
using Catalogue.Domaine.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Catalogue.Infrastructure.Configurations
{
    public class CompanyConfiguration : IEntityTypeConfiguration<Company>
    {
        public void Configure(EntityTypeBuilder<Company> builder)
        {
            builder.ToTable(t =>
            t.HasCheckConstraint("CK_Company_Status", "[Status] In ('Active', 'Inactive')"));

            builder.HasKey(c => c.Id);
            builder.Property(c => c.Name).IsRequired().HasMaxLength(150);
            builder.Property(c => c.Status)
                .HasMaxLength(20)
                .HasDefaultValue(CompanyStatus.Active)
                .HasConversion<string>();
        }
    }
}
