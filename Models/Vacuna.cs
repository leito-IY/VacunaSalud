using System.ComponentModel.DataAnnotations;

namespace VacunaSalud.Models
{
    public class Vacuna
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Escribe el nombre de la vacuna.")]
        [StringLength(80, ErrorMessage = "El nombre no puede pasar de 80 caracteres.")]
        public string Nombre { get; set; } = string.Empty;

        [StringLength(250, ErrorMessage = "La descripción no puede pasar de 250 caracteres.")]
        public string? Descripcion { get; set; }

        public bool Activo { get; set; } = true;
    }
}
