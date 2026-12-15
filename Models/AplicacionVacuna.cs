using System.ComponentModel.DataAnnotations;

namespace VacunaSalud.Models
{
    public class AplicacionVacuna
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un paciente")]
        [Display(Name = "Paciente")]
        public int PacienteId { get; set; }

        public Paciente? Paciente { get; set; }

        [Required(ErrorMessage = "Debe seleccionar una vacuna")]
        [Display(Name = "Vacuna")]
        public int VacunaId { get; set; }

        public Vacuna? Vacuna { get; set; }

        [Required(ErrorMessage = "Debe indicar el número de dosis")]
        [Range(1, 20, ErrorMessage = "La dosis debe ser válida")]
        [Display(Name = "Número de dosis")]
        public int NumeroDosis { get; set; }

        [Required(ErrorMessage = "La fecha es obligatoria")]
        [DataType(DataType.Date)]
        [Display(Name = "Fecha de aplicación")]
        public DateTime FechaAplicacion { get; set; }

        [DataType(DataType.Date)]
        [Display(Name = "Próxima dosis referencial")]
        public DateTime? FechaProximaDosis { get; set; }

        [StringLength(250)]
        [Display(Name = "Observaciones")]
        public string? Observaciones { get; set; }

        [Required]
        [Display(Name = "Usuario responsable")]
        public int UsuarioId { get; set; }

        public Usuario? Usuario { get; set; }

        [Display(Name = "Fecha y hora de registro")]
        public DateTime FechaHoraRegistro { get; set; }

        // Estado del registro
        [Display(Name = "Anulada")]
        public bool Anulada { get; set; } = false;

        // Información de anulación
        [StringLength(250)]
        [Display(Name = "Motivo de anulación")]
        public string? MotivoAnulacion { get; set; }

        [Display(Name = "Fecha y hora de anulación")]
        public DateTime? FechaHoraAnulacion { get; set; }
    }
}
