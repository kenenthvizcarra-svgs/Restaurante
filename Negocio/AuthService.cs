using Microsoft.EntityFrameworkCore;
using Restaurante.Datos;
using Restaurante.Datos.Entidades;

namespace Restaurante.Negocio
{
    public class AuthService
    {
        public Resultado Autenticar(string nombreUsuario, string clave)
        {
            if (string.IsNullOrWhiteSpace(nombreUsuario) || string.IsNullOrEmpty(clave))
                return Resultado.Error("Ingresa usuario y contraseña.");

            try
            {
                using var db = new RestauranteDbContext();
                string login = nombreUsuario.Trim();
                var u = db.Usuarios.AsNoTracking().Include(x => x.Rol)
                          .FirstOrDefault(x => x.NombreUsuario == login);

                if (u is null || !PasswordHasher.Verificar(clave, u.ClaveHash))
                    return Resultado.Error("Usuario o contraseña incorrectos.");

                if (!u.Activo)
                    return Resultado.Error("Tu cuenta está desactivada. Contacta al administrador.");

                // Se guarda en sesión sin el hash de la clave
                Sesion.Iniciar(new Usuario
                {
                    Id = u.Id,
                    NombreUsuario = u.NombreUsuario,
                    NombreCompleto = u.NombreCompleto,
                    Email = u.Email,
                    RolId = u.RolId,
                    NombreRol = u.Rol?.Nombre ?? ""
                });
                return Resultado.Exito($"Bienvenido, {u.NombreCompleto}.");
            }
            catch (Exception ex)
            {
                return Resultado.Error("No se pudo conectar con la base de datos:\n" + ex.Message);
            }
        }
        public void CrearAdminInicial()
        {
            using var db = new RestauranteDbContext();
            if (db.Usuarios.Any()) return;

            var rolAdmin = db.Roles.FirstOrDefault(r => r.Nombre == "Administrador")
                ?? throw new InvalidOperationException("Falta el rol 'Administrador'. Aplica la migración (Update-Database).");

            db.Usuarios.Add(new Usuario
            {
                NombreUsuario = "admin",
                NombreCompleto = "Administrador del Sistema",
                Email = "admin@restaurante.local",
                ClaveHash = PasswordHasher.Hash("Admin123*"),
                RolId = rolAdmin.Id,
                Activo = true
            });
            db.SaveChanges();
        }
    }
}
