using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CityBreaks.Web.Data.Configurations
{
    public class CountryConfiguration : IEntityTypeConfiguration<Country>
    {
        public void Configure(EntityTypeBuilder<Country> builder)
        {
            builder.Property(c => c.Id)
                .HasColumnName("id");

            builder.Property(c => c.CountryCode)
                .HasColumnName("country_code");

            builder.Property(c => c.CountryName)
                .HasMaxLength(100)
                .HasColumnName("country_name");
            builder.HasData(
                new Country { Id = 1, CountryCode = "BR", CountryName = "Brasil" },
                new Country { Id = 2, CountryCode = "PT", CountryName = "Portugal" },
                new Country { Id = 3, CountryCode = "FR", CountryName = "França" }
            );
        }
    }
}
