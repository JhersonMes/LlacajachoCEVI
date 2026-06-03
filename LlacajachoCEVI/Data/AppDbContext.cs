using LlacajachoCEVI.Models;
using Microsoft.EntityFrameworkCore;

namespace LlacajachoCEVI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Rol> Roles { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Mesa> Mesas { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Proveedor> Proveedores { get; set; }
        public DbSet<Platillo> Platillos { get; set; }
        public DbSet<Insumo> Insumos { get; set; }
        public DbSet<PlatilloInsumo> PlatilloInsumos { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<DetallePedido> DetallesPedido { get; set; }
        public DbSet<Pago> Pagos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<PlatilloInsumo>()
                .HasKey(pi => new { pi.PlatilloId, pi.InsumoId });

            modelBuilder.Entity<PlatilloInsumo>()
                .HasOne(pi => pi.Platillo)
                .WithMany(p => p.PlatilloInsumos)
                .HasForeignKey(pi => pi.PlatilloId);

            modelBuilder.Entity<PlatilloInsumo>()
                .HasOne(pi => pi.Insumo)
                .WithMany(i => i.PlatilloInsumos)
                .HasForeignKey(pi => pi.InsumoId);


            modelBuilder.Entity<Platillo>()
                .Property(p => p.Precio)
                .HasColumnType("decimal(10,2)");


            modelBuilder.Entity<DetallePedido>()
                .Property(d => d.PrecioUnitario)
                .HasColumnType("decimal(10,2)");

            modelBuilder.Entity<DetallePedido>()
                .Property(d => d.Subtotal)
                .HasColumnType("decimal(10,2)");


            modelBuilder.Entity<Pedido>()
                .Property(p => p.Total)
                .HasColumnType("decimal(10,2)");

            modelBuilder.Entity<Pedido>()
                .HasOne(p => p.Usuario)
                .WithMany(u => u.Pedidos)
                .HasForeignKey(p => p.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Pedido>()
                .HasOne(p => p.Cliente)
                .WithMany(c => c.Pedidos)
                .HasForeignKey(p => p.ClienteId)
                .OnDelete(DeleteBehavior.SetNull);
            modelBuilder.Entity<PlatilloInsumo>()
                .Property(pi => pi.Cantidad)
                .HasColumnType("decimal(10,2)");

            modelBuilder.Entity<Insumo>()
                .Property(i => i.StockActual)
                .HasColumnType("decimal(10,2)");


            modelBuilder.Entity<Pago>()
                .Property(p => p.MontoPagado)
                .HasColumnType("decimal(10,2)");


            modelBuilder.Entity<Rol>()
                .HasData(
                new Rol { RolId = 1, Nombre = "Administrador"}, 
                new Rol { RolId = 2, Nombre = "Mozo"}, 
                new Rol { RolId = 3, Nombre = "Cajero"}, 
                new Rol { RolId = 4, Nombre = "Cocinero"} 
                );
        }
    }
}
