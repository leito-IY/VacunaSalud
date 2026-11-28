using System.ComponentModel.DataAnnotations;

namespace VacunaSalud.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required, StringLength(60)]
        public string NombreUsuario { get; set; } = string.Empty;

        [Required]
        public string ClaveHash { get; set; } = string.Empty;

        public int RolId { get; set; }
        public Rol? Rol { get; set; }

        public bool Activo { get; set; } = true;
    }
}