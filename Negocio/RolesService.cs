using Microsoft.EntityFrameworkCore;
using Restaurante.Datos;
using Restaurante.Datos.Entidades;

namespace Restaurante.Negocio
{

    public class RolesService
    {

        public List<Rol> Todos()
        {
            using var db = new RestauranteDbContext();
            return db.Roles.AsNoTracking().OrderBy(r => r.Nombre).ToList();
        }

        public Dictionary<string, string> Validar(Rol r)
        {
            var errores = new Dictionary<string, string>();
            string nombre = r.Nombre?.Trim() ?? "";

            if (nombre.Length == 0) errores["Nombre"] = "El nombre es obligatorio.";
            else if (nombre.Length < 3) errores["Nombre"] = "Debe tener al menos 3 caracteres.";
            else if (nombre.Length > 50) errores["Nombre"] = "Máximo 50 caracteres.";

            if (r.Descripcion is { Length: > 200 }) errores["Descripcion"] = "Máximo 200 caracteres.";
            return errores;
        }


        public Resultado Guardar(Rol r)
        {
            r.Nombre = r.Nombre.Trim();
            r.Descripcion = string.IsNullOrWhiteSpace(r.Descripcion) ? null : r.Descripcion.Trim();

            var errores = Validar(r);
            if (errores.Count > 0) return Resultado.Error(string.Join("\n", errores.Values));

            try
            {
                using var db = new RestauranteDbContext();

                if (db.Roles.Any(x => x.Nombre == r.Nombre && x.Id != r.Id))
                    return Resultado.Error("Ya existe un rol con ese nombre.");

                if (r.Id == 0)
                {
                    var nuevo = new Rol { Nombre = r.Nombre, Descripcion = r.Descripcion, Activo = r.Activo };
                    db.Roles.Add(nuevo);
                    db.SaveChanges();
                    r.Id = nuevo.Id;
                    return Resultado.Exito("Rol creado correctamente.");
                }

                var existente = db.Roles.Find(r.Id);
                if (existente is null)
                    return Resultado.Error("El rol ya no existe (otro usuario pudo eliminarlo).");

                existente.Nombre = r.Nombre;
                existente.Descripcion = r.Descripcion;
                existente.Activo = r.Activo;
                db.SaveChanges();
                return Resultado.Exito("Rol actualizado correctamente.");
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
            try
            {
                using var db = new RestauranteDbContext();

                if (db.Usuarios.Any(u => u.RolId == id))
                    return Resultado.Error("No se puede eliminar: hay usuarios asignados a este rol.\n" +
                                           "Reasígnalos o desactiva el rol.");

                var rol = db.Roles.Find(id);
                if (rol is null) return Resultado.Error("El rol ya no existe.");

                db.Roles.Remove(rol);
                db.SaveChanges();
                return Resultado.Exito("Rol eliminado correctamente.");
            }
            catch (Exception ex)
            {
                return Resultado.Error("No se pudo eliminar: " + (ex.InnerException?.Message ?? ex.Message));
            }
        }
    }
}
