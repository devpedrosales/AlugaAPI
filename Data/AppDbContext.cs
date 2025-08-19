using Microsoft.EntityFrameworkCore;
using AlugaAPI.Model;

namespace AlugaAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Entregadores> Entregadores { get; set; }
        public DbSet<Motos> Motos { get; set; }
        public DbSet<Locacao> Locacoes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Relacionamento Locacao -> Entregador
            modelBuilder.Entity<Locacao>()
                .HasOne(l => l.Entregador)
                .WithMany()
                .HasForeignKey(l => l.EntregadorId)
                .OnDelete(DeleteBehavior.Restrict);

            // Relacionamento Locacao -> Moto
            modelBuilder.Entity<Locacao>()
                .HasOne(l => l.Moto)
                .WithMany()
                .HasForeignKey(l => l.MotoId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}



