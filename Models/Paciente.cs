using System.ComponentModel.DataAnnotations;

namespace VacunaSalud.Models
{
    public class Paciente
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(50, ErrorMessage = "El nombre no puede superar los 50 caracteres")]
        [Display(Name = "Nombre")]
        public string nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio")]
        [StringLength(50, ErrorMessage = "El apellido no puede superar los 50 caracteres")]
        [Display(Name = "Apellido")]
        public string apellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "El DNI es obligatorio")]
        [StringLength(8, ErrorMessage = "El DNI debe tener 8 caracteres")]
        [Display(Name = "DNI")]
        public string dni { get; set; } = string.Empty;

        [Required(ErrorMessage = "La fecha de nacimiento es obligatoria")]
        [Display(Name = "Fecha de nacimiento")]
        public DateTime fechaNacimiento { get; set; }

        [Required(ErrorMessage = "El sexo es obligatorio")]
        [Display(Name = "Sexo")]
        public string sexo { get; set; } = string.Empty;

        [StringLength(15, ErrorMessage = "El teléfono no puede superar los 15 caracteres")]
        [Display(Name = "Teléfono")]
        public string? telefono { get; set; }

        [StringLength(150, ErrorMessage = "La dirección no puede superar los 150 caracteres")]
        [Display(Name = "Dirección")]
        public string? direccion { get; set; }

        [Display(Name = "Estado")]
        public bool estado { get; set; } = true;
    }
}