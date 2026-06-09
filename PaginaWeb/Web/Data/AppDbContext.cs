using Microsoft.EntityFrameworkCore;
using Web.Data.Tables;
using Web.Models;

namespace Web.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Producto> Productos { get; set; }
        public DbSet<ProductoVariante> ProductoVariantes { get; set; }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Compra> Compras { get; set; }
        public DbSet<CompraDetalle> CompraDetalles { get; set; }

        public DbSet<Evento> Eventos { get; set; }
        public DbSet<TipoEvento> TiposEvento { get; set; }
        public DbSet<ConfiguracionEvento> ConfiguracionesEvento { get; set; }
        public DbSet<Web.Models.CarritoItem> CarritoItem { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Compra>().OwnsOne(c => c.Audit);

            modelBuilder.Entity<ProductoVariante>()
                .HasOne(pv => pv.Producto)
                .WithMany(p => p.Variantes)
                .HasForeignKey(pv => pv.IdProducto);

            modelBuilder.Entity<Producto>().HasData(
        new Producto
        {
            IdProducto = 1,
            Nombre = "Calzas térmicas",
            Descripcion = "Calzas peluche estilo Morley.",
            Precio = 15000,
            Activo = true,
            //ImageUrl = "https://images.unsplash.com/photo-1506152983158-b4a74a01c721?w=500" // Una foto de stock para probar
        });

            modelBuilder.Entity<ProductoVariante>().HasData(
                new ProductoVariante { IdVariante = 1, IdProducto = 1, Color = "Negro", Talle = "S", Stock = 15 },
                new ProductoVariante { IdVariante = 2, IdProducto = 1, Color = "Gris Claro", Talle = "S", Stock = 10 },
                new ProductoVariante { IdVariante = 3, IdProducto = 1, Color = "Gris Oscuro", Talle = "S", Stock = 8 },
                new ProductoVariante { IdVariante = 4, IdProducto = 1, Color = "Negro", Talle = "M", Stock = 10 },
                new ProductoVariante { IdVariante = 5, IdProducto = 1, Color = "Gris Claro", Talle = "M", Stock = 8 },
                new ProductoVariante { IdVariante = 6, IdProducto = 1, Color = "Gris Oscuro", Talle = "M", Stock = 10 },
                new ProductoVariante { IdVariante = 7, IdProducto = 1, Color = "Negro", Talle = "L", Stock = 8 },
                new ProductoVariante { IdVariante = 8, IdProducto = 1, Color = "Gris Claro", Talle = "L", Stock = 8 },
                new ProductoVariante { IdVariante = 9, IdProducto = 1, Color = "Gris Oscuro", Talle = "L", Stock = 8 }
            );
        }
    }
}