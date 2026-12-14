using AgenciaTurismo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgenciaTurismo.Data.Configurations
{
    public class CidadeDestinoConfiguration : IEntityTypeConfiguration<CidadeDestino>
    {
        public void Configure(EntityTypeBuilder<CidadeDestino> builder)
        {
            builder.Property(c => c.Id)
                .HasColumnName("id");

            builder.Property(c => c.Nome)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("nome");

            builder.Property(c => c.PaisDestinoId)
                .HasColumnName("pais_destino_id");

            builder.HasData(
                new CidadeDestino { Id = 1, Nome = "Rio de Janeiro", PaisDestinoId = 1 },
                new CidadeDestino { Id = 2, Nome = "Salvador", PaisDestinoId = 1 },
                new CidadeDestino { Id = 3, Nome = "Gramado", PaisDestinoId = 1 },
                new CidadeDestino { Id = 4, Nome = "Lisboa", PaisDestinoId = 2 },
                new CidadeDestino { Id = 5, Nome = "Porto", PaisDestinoId = 2 },
                new CidadeDestino { Id = 6, Nome = "Paris", PaisDestinoId = 3 },
                new CidadeDestino { Id = 7, Nome = "Roma", PaisDestinoId = 4 },
                new CidadeDestino { Id = 8, Nome = "Veneza", PaisDestinoId = 4 },
                new CidadeDestino { Id = 9, Nome = "Buenos Aires", PaisDestinoId = 5 }
            );
        }
    }
}
