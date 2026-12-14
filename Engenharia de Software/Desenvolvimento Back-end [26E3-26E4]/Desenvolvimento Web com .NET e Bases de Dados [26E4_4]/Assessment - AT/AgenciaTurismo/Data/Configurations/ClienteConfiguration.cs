using AgenciaTurismo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgenciaTurismo.Data.Configurations
{
    public class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
    {
        public void Configure(EntityTypeBuilder<Cliente> builder)
        {
            builder.Property(c => c.Id)
                .HasColumnName("id");

            builder.Property(c => c.Nome)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("nome");

            builder.Property(c => c.Email)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("email");

            builder.Property(c => c.DataCadastro)
                .HasColumnName("data_cadastro");

            builder.Property(c => c.DeletedAt)
                .HasColumnName("deleted_at");

            builder.HasData(
                new Cliente { Id = 1, Nome = "Ana Souza", Email = "ana.souza@email.com", DataCadastro = new DateTime(2026, 10, 5) },
                new Cliente { Id = 2, Nome = "Bruno Lima", Email = "bruno.lima@email.com", DataCadastro = new DateTime(2026, 11, 12) },
                new Cliente { Id = 3, Nome = "Carla Mendes", Email = "carla.mendes@email.com", DataCadastro = new DateTime(2026, 12, 1) }
            );
        }
    }
}
