using System.Net.Mail;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using Restaurante.Datos;
using Restaurante.Datos.Entidades;

namespace Restaurante.Negocio
{
    public class UsuariosService
    {
        private static readonly Regex PatronUsuario = new(@"^[A-Za-z0-9_.]{3,50}$", RegexOptions.Compiled);

        public List<Usuario> Todos()
        {
            using var db = new RestauranteDbContext();
            var filas = db.Usuarios
                .AsNoTracking()
                .OrderBy(u => u.NombreUsuario)
                .Select(u => new
                {
                    u.Id, u.NombreUsuario, u.NombreCompleto, u.Email,
                    u.Activo, u.FechaCreacion, u.RolId,
                    NombreRol = u.Rol!.Nombre
                })
                .ToList();

            return filas.Select(f => new Usuario
            {
                Id = f.Id,
                NombreUsuario = f.NombreUsuario,
                NombreCompleto = f.NombreCompleto,
                Email = f.Email,
                Activo = f.Activo,
                FechaCreacion = f.FechaCreacion,
                RolId = f.RolId,
                NombreRol = f.NombreRol
            }).ToList();
        }

        public Dictionary<string, string> Validar(Usuario u, string clave)
        {
            var e = new Dictionary<string, string>();

            if (!PatronUsuario.IsMatch(u.NombreUsuario ?? ""))
                e["NombreUsuario"] = "3 a 50 caracteres: letras, números, punto o guion bajo.";

            string nombre = u.NombreCompleto?.Trim() ?? "";
            if (nombre.Length < 3 || nombre.Length > 100)
                e["NombreCompleto"] = "El nombre completo debe tener entre 3 y 100 caracteres.";

            if (!EmailValido(u.Email))
                e["Email"] = "Correo electrónico no válido.";

            if (u.RolId <= 0)
                e["RolId"] = "Selecciona un rol.";

            if (u.Id == 0 && string.IsNullOrEmpty(clave))
                e["Clave"] = "La contraseña es obligatoria para un usuario nuevo.";
            else if (!string.IsNullOrEmpty(clave) && !ClaveSegura(clave))
                e["Clave"] = "Mínimo 8 caracteres, con al menos una letra y un número.";

            return e;
        }

        public Resultado Guardar(Usuario u, string clave)
        {
            u.NombreUsuario = u.NombreUsuario.Trim();
            u.NombreCompleto = u.NombreCompleto.Trim();
            u.Email = u.Email.Trim().ToLowerInvariant();

            var errores = Validar(u, clave);
            if (errores.Count > 0) return Resultado.Error(string.Join("\n", errores.Values));

            if (u.Id != 0 && u.Id == Sesion.UsuarioActual?.Id && !u.Activo)
                return Resultado.Error("No puedes desactivar tu propia cuenta.");

            try
            {
                using var db = new RestauranteDbContext();

                if (db.Usuarios.Any(x => x.NombreUsuario == u.NombreUsuario && x.Id != u.Id))
                    return Resultado.Error("Ya existe un usuario con ese nombre de usuario.");
                if (db.Usuarios.Any(x => x.Email == u.Email && x.Id != u.Id))
                    return Resultado.Error("Ya existe un usuario con ese correo.");

                if (u.Id == 0)
                {
                    var nuevo = new Usuario
                    {
                        NombreUsuario = u.NombreUsuario,
                        NombreCompleto = u.NombreCompleto,
                        Email = u.Email,
                        ClaveHash = PasswordHasher.Hash(clave),
                        RolId = u.RolId,
                        Activo = u.Activo
                    };
                    db.Usuarios.Add(nuevo);
                    db.SaveChanges();
                    u.Id = nuevo.Id;
                    return Resultado.Exito("Usuario creado correctamente.");
                }

                var existente = db.Usuarios.Find(u.Id);
                if (existente is null)
                    return Resultado.Error("El usuario ya no existe (otro usuario pudo eliminarlo).");

                existente.NombreUsuario = u.NombreUsuario;
                existente.NombreCompleto = u.NombreCompleto;
                existente.Email = u.Email;
                existente.RolId = u.RolId;
                existente.Activo = u.Activo;
                if (!string.IsNullOrEmpty(clave))
                    existente.ClaveHash = PasswordHasher.Hash(clave);

                db.SaveChanges();
                return Resultado.Exito("Usuario actualizado correctamente.");
            }
            catch (DbUpdateException ex)
            {
                return Resultado.Error("No se pudo guardar en la base de datos:\n" + (ex.InnerException?.Message ?? ex.Message));
            }
            catch (Exception ex)
            {
                return Resultado.Error("Error inesperado: " + ex.Message);
            }
        }

        public Resultado Eliminar(int id)
        {
            if (id == Sesion.UsuarioActual?.Id)
                return Resultado.Error("No puedes eliminar tu propia cuenta mientras tienes la sesión abierta.");
            try
            {
                using var db = new RestauranteDbContext();
                var u = db.Usuarios.Find(id);
                if (u is null) return Resultado.Error("El usuario ya no existe.");

                db.Usuarios.Remove(u);
                db.SaveChanges();
                return Resultado.Exito("Usuario eliminado correctamente.");
            }
            catch (Exception ex)
            {
                return Resultado.Error("No se pudo eliminar: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }

        private static bool EmailValido(string? email)
        {
            if (string.IsNullOrWhiteSpace(email) || email.Length > 100) return false;
            try { return new MailAddress(email.Trim()).Address == email.Trim(); }
            catch (FormatException) { return false; }
        }

        private static bool ClaveSegura(string c) =>
            c.Length >= 8 && c.Any(char.IsLetter) && c.Any(char.IsDigit);
    }
}
