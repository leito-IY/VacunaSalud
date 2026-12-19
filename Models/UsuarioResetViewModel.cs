using System.ComponentModel.DataAnnotations;

namespace VacunaSalud.Models
{
    public class UsuarioResetViewModel
    {
        public int Id { get; set; }
        public string NombreUsuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese la nueva contraseña.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)[\x21-\x7E]{8,64}$",
            ErrorMessage = "Mínimo 8 caracteres con mayúscula, minúscula y número (sin espacios ni tildes).")]
        [DataType(DataType.Password)]
        [Display(Name = "Nueva contraseña")]
        public string Clave { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirme la contraseña.")]
        [Compare(nameof(Clave), ErrorMessage = "Las contraseñas no coinciden.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmar contraseña")]
        public string ConfirmarClave { get; set; } = string.Empty;
    }
}