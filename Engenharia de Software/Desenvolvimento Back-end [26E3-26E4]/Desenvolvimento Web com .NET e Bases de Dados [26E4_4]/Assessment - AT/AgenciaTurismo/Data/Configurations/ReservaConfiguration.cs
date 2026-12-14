using AgenciaTurismo.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AgenciaTurismo.Data.Configurations
{
    public class ReservaConfiguration : IEntityTypeConfiguration<Reserva>
    {
        public void Configure(EntityTypeBuilder<Reserva> builder)
        {
            builder.Property(r => r.Id)
                .HasColumnName("id");

            builder.Property(r => r.ClienteId)
                .HasColumnName("cliente_id");

            builder.Property(r => r.PacoteTuristicoId)
                .HasColumnName("pacote_turistico_id");

            builder.Property(r => r.DataReserva)
                .HasColumnName("data_reserva");

            builder.Property(r => r.ContatoEmergencia)
                .IsRequired()
                .HasMaxLength(100)
                .HasColumnName("contato_emergencia");

            // Relacionamento N:1 com Cliente: um cliente pode realizar várias reservas. Restrict impede apagar fisicamente um cliente que possui reservas.
            builder.HasOne(r => r.Cliente)
                .WithMany(c => c.Reservas)
                .HasForeignKey(r => r.ClienteId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento N:1 com PacoteTuristico: um pacote recebe várias reservas.
            builder.HasOne(r => r.PacoteTuristico)
                .WithMany(p => p.Reservas)
                .HasForeignKey(r => r.PacoteTuristicoId)
                .OnDelete(DeleteBehavior.Restrict);

            // Regra de negócio: o cliente não pode reservar o mesmo pacote mais de uma vez para a mesma data.
            builder.HasIndex(r => new { r.ClienteId, r.PacoteTuristicoId, r.DataReserva })
                .IsUnique();

            builder.HasData(
                new Reserva { Id = 1, ClienteId = 1, PacoteTuristicoId = 2, DataReserva = new DateTime(2026, 12, 1), ContatoEmergencia = "José Souza - (21) 98888-1111" },
                new Reserva { Id = 2, ClienteId = 2, PacoteTuristicoId = 2, DataReserva = new DateTime(2026, 12, 2), ContatoEmergencia = "Marta Lima - (11) 97777-2222" },
                new Reserva { Id = 3, ClienteId = 1, PacoteTuristicoId = 1, DataReserva = new DateTime(2026, 12, 5), ContatoEmergencia = "José Souza - (21) 98888-1111" },
                new Reserva { Id = 4, ClienteId = 3, PacoteTuristicoId = 5, DataReserva = new DateTime(2026, 11, 1), ContatoEmergencia = "Paulo Mendes - (31) 96666-3333" }
            );
        }
    }
}
