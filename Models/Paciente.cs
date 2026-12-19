using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace VacunaSalud.Models
{
    public class Paciente
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Ingrese el nombre.")]
        [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ' ]{2,50}$",
            ErrorMessage = "El nombre solo puede tener letras (entre 2 y 50 caracteres).")]
        [TextoReal(ErrorMessage = "Ingrese un nombre real.")]
        [Display(Name = "Nombres")]
        public string nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese el apellido.")]
        [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ' ]{2,50}$",
            ErrorMessage = "El apellido solo puede tener letras (entre 2 y 50 caracteres).")]
        [TextoReal(ErrorMessage = "Ingrese un apellido real.")]
        [Display(Name = "Apellidos")]
        public string apellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese el DNI.")]
        [RegularExpression(@"^\d{8}$", ErrorMessage = "El DNI debe tener exactamente 8 dígitos.")]
        [NumeroReal(ErrorMessage = "Ingrese un DNI real (no repetido ni en secuencia).")]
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
        [NumeroReal(ErrorMessage = "Ingrese un celular real (no repetido ni en secuencia).")]
        [Display(Name = "Celular")]
        public string telefono { get; set; } = string.Empty;

        [CorreoObligatorio]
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

    // El correo es obligatorio y debe tener formato completo: nombre@dominio.com
    public class CorreoObligatorioAttribute : ValidationAttribute
    {
        private static readonly Regex Formato =
            new(@"^[A-Za-z0-9._%+\-]+@[A-Za-z0-9\-]+(\.[A-Za-z0-9\-]+)*\.[A-Za-z]{2,}$");

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var correo = (value as string)?.Trim();
            if (string.IsNullOrEmpty(correo))
                return new ValidationResult("Ingrese el correo electrónico.");
            if (correo.Length > 100 || !Formato.IsMatch(correo))
                return new ValidationResult("Ingrese un correo válido, por ejemplo nombre@gmail.com.");
            return ValidationResult.Success;
        }
    }

    // Rechaza números falsos: todos iguales, 5+ dígitos repetidos seguidos o secuencias de 6+.
    public class NumeroRealAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var n = value as string;
            if (string.IsNullOrEmpty(n)) return ValidationResult.Success; // lo cubre [Required]

            if (n.Distinct().Count() == 1 || Regex.IsMatch(n, @"(\d)\1{4,}") || TieneSecuencia(n, 6))
                return new ValidationResult(ErrorMessage);
            return ValidationResult.Success;
        }

        private static bool TieneSecuencia(string n, int largo)
        {
            int asc = 1, desc = 1;
            for (int i = 1; i < n.Length; i++)
            {
                asc = n[i] == n[i - 1] + 1 ? asc + 1 : 1;
                desc = n[i] == n[i - 1] - 1 ? desc + 1 : 1;
                if (asc >= largo || desc >= largo) return true;
            }
            return false;
        }
    }

    // Rechaza nombres falsos como "aaaa" (una sola letra repetida).
    public class TextoRealAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            var t = (value as string)?.Replace(" ", "").ToLower();
            if (string.IsNullOrEmpty(t)) return ValidationResult.Success;
            if (t.Length >= 3 && t.Distinct().Count() == 1)
                return new ValidationResult(ErrorMessage);
            return ValidationResult.Success;
        }
    }
}