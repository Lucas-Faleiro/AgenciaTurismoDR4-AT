using AgenciaDeTurismo.Models;
using Microsoft.EntityFrameworkCore;

namespace AgenciaDeTurismo.Data
{
    public class AgenciaDeTurismoContext : DbContext
    {
        public AgenciaDeTurismoContext(DbContextOptions<AgenciaDeTurismoContext> options)
            : base(options)
        {
        }

        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<PaisDestino> PaisesDestino { get; set; }
        public DbSet<CidadeDestino> CidadesDestino { get; set; }
        public DbSet<PacoteTuristico> PacotesTuristicos { get; set; }
        public DbSet<Reserva> Reservas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<PacoteTuristico>()
                .HasMany(p => p.CidadesDestino)
                .WithMany()
                .UsingEntity(j =>
                {
                    j.ToTable("PacoteTuristicoCidadeDestino");
                    j.HasData(
                        new { PacoteTuristicoId = 1, CidadesDestinoId = 1 },
                        new { PacoteTuristicoId = 3, CidadesDestinoId = 2 },
                        new { PacoteTuristicoId = 3, CidadesDestinoId = 3 });
                });

            modelBuilder.Entity<CidadeDestino>()
                .HasOne(c => c.PaisDestino)
                .WithMany(p => p.Cidades)
                .HasForeignKey(c => c.PaisId);

            modelBuilder.Entity<Reserva>().HasQueryFilter(r => r.DeletedAt == null);

            modelBuilder.Entity<PaisDestino>().HasData(
                new PaisDestino { Id = 1, Nome = "França" },
                new PaisDestino { Id = 2, Nome = "Brasil" });

            modelBuilder.Entity<CidadeDestino>().HasData(
                new CidadeDestino { Id = 1, Nome = "Paris", PaisId = 1 },
                new CidadeDestino { Id = 2, Nome = "Rio de Janeiro", PaisId = 2 },
                new CidadeDestino { Id = 3, Nome = "Salvador", PaisId = 2 });

            modelBuilder.Entity<PacoteTuristico>().HasData(
                new PacoteTuristico { Id = 1, Titulo = "Paris Romântica", DataInicio = new DateTime(2027, 3, 10), CapacidadeMaxima = 20, Preco = 850.00m },
                new PacoteTuristico { Id = 2, Titulo = "Aventura na Patagônia", DataInicio = new DateTime(2027, 5, 2), CapacidadeMaxima = 12, Preco = 620.50m },
                new PacoteTuristico { Id = 3, Titulo = "Praias do Nordeste", DataInicio = new DateTime(2027, 1, 15), CapacidadeMaxima = 30, Preco = 399.90m });

            modelBuilder.Entity<Cliente>().HasData(
                new Cliente { Id = 1, Nome = "Ana Souza", Email = "ana.souza@exemplo.com" },
                new Cliente { Id = 2, Nome = "Bruno Lima", Email = "bruno.lima@exemplo.com" });
        }
    }
}
