using System.ComponentModel.DataAnnotations;

namespace VacunaSalud.Models
{
    public class Paciente
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ingrese el nombre.")]
        [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ' ]{2,50}$",
            ErrorMessage = "El nombre solo puede tener letras (entre 2 y 50 caracteres).")]
        [Display(Name = "Nombres")]
        public string nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese el apellido.")]
        [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ' ]{2,50}$",
            ErrorMessage = "El apellido solo puede tener letras (entre 2 y 50 caracteres).")]
        [Display(Name = "Apellidos")]
        public string apellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese el DNI.")]
        [RegularExpression(@"^\d{8}$", ErrorMessage = "El DNI debe tener exactamente 8 dígitos.")]
        [Display(Name = "DNI")]
        public string dni { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese la fecha de nacimiento.")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        [FechaNacimientoValida]
        [Display(Name = "Fecha de nacimiento")]
        public DateTime fechaNacimiento { get; set; }

        [Required(ErrorMessage = "Seleccione el sexo.")]
        [Display(Name = "Sexo")]
        public string sexo { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese el teléfono.")]
        [RegularExpression(@"^9\d{8}$", ErrorMessage = "El celular debe tener 9 dígitos y empezar con 9.")]
        [Display(Name = "Celular")]
        public string telefono { get; set; } = string.Empty;

        [EmailAddress(ErrorMessage = "Ingrese un correo válido, por ejemplo nombre@correo.com.")]
        [Display(Name = "Correo electrónico")]
        public string? correo { get; set; }

        [Required(ErrorMessage = "Ingrese la dirección.")]
        [Display(Name = "Dirección")]
        public string direccion { get; set; } = string.Empty;

        [Display(Name = "Activo")]
        public bool estado { get; set; } = true;
    }

    // La fecha de nacimiento no puede ser futura ni anterior a 1900.
    public class FechaNacimientoValidaAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is DateTime fecha)
            {
                if (fecha.Date > DateTime.Today)
                    return new ValidationResult("La fecha de nacimiento no puede ser futura.");
                if (fecha.Date < new DateTime(1900, 1, 1))
                    return new ValidationResult("La fecha de nacimiento no puede ser anterior a 1900.");
            }
            return ValidationResult.Success;
        }
    }
}
