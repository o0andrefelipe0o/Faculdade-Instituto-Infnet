using AgenciaTurismo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgenciaTurismo.Data.Configurations
{
    public class PaisDestinoConfiguration : IEntityTypeConfiguration<PaisDestino>
    {
        public void Configure(EntityTypeBuilder<PaisDestino> builder)
        {
            builder.Property(p => p.Id)
                .HasColumnName("id");

            builder.Property(p => p.Nome)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("nome");

            builder.Property(p => p.CodigoIso)
                .IsRequired()
                .HasMaxLength(2)
                .HasColumnName("codigo_iso");

            // Não permite dois países com o mesmo código ISO.
            builder.HasIndex(p => p.CodigoIso)
                .IsUnique();

            // Relacionamento 1:N: um país possui várias cidades de destino.
            builder.HasMany(p => p.Cidades)
                .WithOne(c => c.PaisDestino)
                .HasForeignKey(c => c.PaisDestinoId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasData(
                new PaisDestino { Id = 1, Nome = "Brasil", CodigoIso = "BR" },
                new PaisDestino { Id = 2, Nome = "Portugal", CodigoIso = "PT" },
                new PaisDestino { Id = 3, Nome = "França", CodigoIso = "FR" },
                new PaisDestino { Id = 4, Nome = "Itália", CodigoIso = "IT" },
                new PaisDestino { Id = 5, Nome = "Argentina", CodigoIso = "AR" }
            );
        }
    }
}
