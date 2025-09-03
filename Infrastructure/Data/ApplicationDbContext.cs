using Dominio.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        public DbSet<Producto> Productos { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Producto>(entity =>
            {
                entity.HasKey(e => e.Uid);
                entity.Property(e => e.Uid).ValueGeneratedOnAdd();
                entity.Property(e => e.Nombre).IsRequired().HasMaxLength(250);
                entity.Property(e => e.Precio).HasColumnType("decimal(18,2)");
            });

            modelBuilder.Entity<Pedido>(entity =>
            {
                entity.HasKey(e => e.Uid);
                entity.Property(e => e.Uid).ValueGeneratedOnAdd();
                entity.Property(e => e.Fecha).IsRequired();
                entity.Property(e => e.Total).HasColumnType("decimal(18,2)");
                entity.Property(e => e.ProductoUid).IsRequired();
                entity.Property(e => e.Cantidad).IsRequired();

                entity.HasOne(p => p.Producto)
                      .WithMany()
                      .HasForeignKey(p => p.ProductoUid);
            });
        }
    }
}
