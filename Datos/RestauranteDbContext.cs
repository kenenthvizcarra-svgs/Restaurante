using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Restaurante.Datos.Entidades;
namespace Restaurante.Datos
{
    public class RestauranteDbContext:DbContext
    {

        public DbSet<Producto> Productos { get; set; }
        public DbSet<Categorias> Categorias { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("server=.;uid=sa;pwd=123;database=restaurnte;" +
                "Trusted_Connection=true;TrustServerCertificate=true");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<Rol>(e =>
            {
                e.HasIndex(r => r.Nombre).IsUnique();
                e.HasData(
                    new Rol { Id = 1, Nombre = "Administrador", Descripcion = "Acceso total al sistema", Activo = true },
                    new Rol { Id = 2, Nombre = "Mesero", Descripcion = "Toma de pedidos y atención en mesa", Activo = true },
                    new Rol { Id = 3, Nombre = "Cajero", Descripcion = "Cobros y cierre de caja", Activo = true },
                    new Rol { Id = 4, Nombre = "Cocinero", Descripcion = "Preparación de pedidos", Activo = true });
            });

     
            modelBuilder.Entity<Usuario>(e =>
            {
                e.HasIndex(u => u.NombreUsuario).IsUnique();
                e.HasIndex(u => u.Email).IsUnique();
                e.HasOne(u => u.Rol)
                 .WithMany()
                 .HasForeignKey(u => u.RolId)
                 .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
