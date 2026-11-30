using Restaurante.Datos.Entidades;

namespace Restaurante.Negocio
{
    public static class Sesion
    {
        public static Usuario? UsuarioActual { get; private set; }

        public static bool EsAdministrador =>
            string.Equals(UsuarioActual?.NombreRol, "Administrador", StringComparison.OrdinalIgnoreCase);

        public static void Iniciar(Usuario u) => UsuarioActual = u;
        public static void Cerrar() => UsuarioActual = null;
    }
}
