namespace Restaurante.Negocio
{
    public record Resultado(bool Ok, string Mensaje)
    {
        public static Resultado Exito(string mensaje) => new(true, mensaje);
        public static Resultado Error(string mensaje) => new(false, mensaje);
    }
}
