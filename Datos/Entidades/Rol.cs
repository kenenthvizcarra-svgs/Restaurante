using System.ComponentModel.DataAnnotations;

namespace Restaurante.Datos.Entidades
{
    public class Rol
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Nombre { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Descripcion { get; set; }

        public bool Activo { get; set; } = true;

        public override string ToString() => Nombre;
    }
}
