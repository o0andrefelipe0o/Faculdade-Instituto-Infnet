using AgenciaTurismo.Data.Configurations;
using AgenciaTurismo.Models;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Data
{
    // Exercício 9 - Contexto do EF Core com um DbSet para cada entidade do domínio.
    // Registrado no Program.cs com o provedor SQLite.
    public class AgenciaTurismoContext : DbContext
    {
        public AgenciaTurismoContext(DbContextOptions<AgenciaTurismoContext> options)
            : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; } = default!;

        public DbSet<PaisDestino> PaisesDestino { get; set; } = default!;

        public DbSet<CidadeDestino> CidadesDestino { get; set; } = default!;

        public DbSet<PacoteTuristico> PacotesTuristicos { get; set; } = default!;

        public DbSet<Reserva> Reservas { get; set; } = default!;

        // Exercício 10 - As configurações de colunas, relacionamentos e seed data ficam em classes separadas (Fluent API).
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new ClienteConfiguration());

            modelBuilder.ApplyConfiguration(new PaisDestinoConfiguration());

            modelBuilder.ApplyConfiguration(new CidadeDestinoConfiguration());

            modelBuilder.ApplyConfiguration(new PacoteTuristicoConfiguration());

            modelBuilder.ApplyConfiguration(new ReservaConfiguration());
        }
    }
}
