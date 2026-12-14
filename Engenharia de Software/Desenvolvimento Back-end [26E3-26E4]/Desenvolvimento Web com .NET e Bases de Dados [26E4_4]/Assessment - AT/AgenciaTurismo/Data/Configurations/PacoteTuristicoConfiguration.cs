using AgenciaTurismo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgenciaTurismo.Data.Configurations
{
    public class PacoteTuristicoConfiguration : IEntityTypeConfiguration<PacoteTuristico>
    {
        public void Configure(EntityTypeBuilder<PacoteTuristico> builder)
        {
            builder.Property(p => p.Id)
                .HasColumnName("id");

            builder.Property(p => p.Titulo)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("titulo");

            builder.Property(p => p.DataInicio)
                .HasColumnName("data_inicio");

            builder.Property(p => p.QuantidadeDias)
                .HasColumnName("quantidade_dias");

            builder.Property(p => p.CapacidadeMaxima)
                .HasColumnName("capacidade_maxima");

            builder.Property(p => p.Preco)
                .HasColumnName("preco");

            /*
             * Relacionamento N:N: um pacote turístico pode incluir vários destinos e uma cidade de destino pode fazer parte de vários pacotes.
             * O EF Core cria a tabela de junção PacotesDestinos com as duas chaves estrangeiras.
             */
            builder.HasMany(p => p.Destinos)
                .WithMany(c => c.Pacotes)
                .UsingEntity<Dictionary<string, object>>(
                    "PacotesDestinos",
                    destino => destino
                        .HasOne<CidadeDestino>()
                        .WithMany()
                        .HasForeignKey("cidade_destino_id"),
                    pacote => pacote
                        .HasOne<PacoteTuristico>()
                        .WithMany()
                        .HasForeignKey("pacote_turistico_id"),
                    juncao =>
                    {
                        juncao.HasKey("pacote_turistico_id", "cidade_destino_id");

                        juncao.HasData(
                            new { pacote_turistico_id = 1, cidade_destino_id = 1 },
                            new { pacote_turistico_id = 1, cidade_destino_id = 2 },
                            new { pacote_turistico_id = 2, cidade_destino_id = 3 },
                            new { pacote_turistico_id = 3, cidade_destino_id = 4 },
                            new { pacote_turistico_id = 3, cidade_destino_id = 5 },
                            new { pacote_turistico_id = 4, cidade_destino_id = 6 },
                            new { pacote_turistico_id = 4, cidade_destino_id = 7 },
                            new { pacote_turistico_id = 4, cidade_destino_id = 8 },
                            new { pacote_turistico_id = 5, cidade_destino_id = 9 }
                        );
                    });

            builder.HasData(
                new PacoteTuristico { Id = 1, Titulo = "Encantos do Rio e Salvador", DataInicio = new DateTime(2027, 3, 15), QuantidadeDias = 7, CapacidadeMaxima = 20, Preco = 450.00m },
                new PacoteTuristico { Id = 2, Titulo = "Serra Gaúcha em Gramado", DataInicio = new DateTime(2027, 7, 10), QuantidadeDias = 4, CapacidadeMaxima = 3, Preco = 380.00m },
                new PacoteTuristico { Id = 3, Titulo = "Portugal Clássico", DataInicio = new DateTime(2027, 4, 5), QuantidadeDias = 10, CapacidadeMaxima = 15, Preco = 620.00m },
                new PacoteTuristico { Id = 4, Titulo = "Paris, Roma e Veneza", DataInicio = new DateTime(2027, 5, 18), QuantidadeDias = 12, CapacidadeMaxima = 10, Preco = 890.00m },
                new PacoteTuristico { Id = 5, Titulo = "Buenos Aires Express", DataInicio = new DateTime(2026, 11, 20), QuantidadeDias = 5, CapacidadeMaxima = 12, Preco = 310.00m }
            );
        }
    }
}
