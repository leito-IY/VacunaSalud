using System.ComponentModel.DataAnnotations;

namespace VacunaSalud.Models
{
    public class MensajeSoporte
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ingrese su nombre.")]
        [StringLength(80, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 80 caracteres.")]
        [Display(Name = "Nombre completo")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese su correo.")]
        [EmailAddress(ErrorMessage = "Ingrese un correo válido.")]
        [StringLength(100)]
        [Display(Name = "Correo")]
        public string Correo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Seleccione el motivo.")]
        [StringLength(60)]
        [Display(Name = "Motivo")]
        public string Motivo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Escriba su mensaje.")]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "El mensaje debe tener entre 10 y 500 caracteres.")]
        [Display(Name = "Mensaje")]
        public string Mensaje { get; set; } = string.Empty;

        public DateTime FechaEnvio { get; set; } = DateTime.Now;

        public bool Atendido { get; set; }

        public DateTime? FechaAtencion { get; set; }
        [StringLength(300)]
        public string? Respuesta { get; set; }

        [StringLength(100)]
        public string? AtendidoPor { get; set; }
    }
}