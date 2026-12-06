using CityBreaks.Web.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CityBreaks.Web.Data.Configurations
{
    public class PropertyConfiguration : IEntityTypeConfiguration<Property>
    {
        public void Configure(EntityTypeBuilder<Property> builder)
        {
            builder.Property(p => p.Id)
                .HasColumnName("id");

            builder.Property(p => p.Name)
                .HasMaxLength(100)
                .HasColumnName("property_name");

            builder.Property(p => p.PricePerNight)
                .HasColumnName("price_per_night");

            builder.Property(p => p.CityId)
                .HasColumnName("city_id");

            builder.Property(p => p.DeletedAt)
                .HasColumnName("deleted_at");

            builder.HasData(
                new Property { Id = 1, Name = "Hotel Central", PricePerNight = 250.00m, CityId = 1 },
                new Property { Id = 2, Name = "Pousada Pampulha", PricePerNight = 180.00m, CityId = 1 },
                new Property { Id = 3, Name = "Hotel Copacabana", PricePerNight = 420.00m, CityId = 2 },
                new Property { Id = 4, Name = "Lisboa Centro", PricePerNight = 350.00m, CityId = 3 },
                new Property { Id = 5, Name = "Paris Charm", PricePerNight = 500.00m, CityId = 4 }
            );
        }
    }
}
