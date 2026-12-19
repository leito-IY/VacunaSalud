using System.ComponentModel.DataAnnotations;

namespace VacunaSalud.Models
{
    public class UsuarioCrearViewModel
    {
        [Required(ErrorMessage = "Ingrese el nombre completo.")]
        [RegularExpression(@"^[A-Za-zÁÉÍÓÚÜÑáéíóúüñ' ]{5,100}$",
            ErrorMessage = "El nombre solo puede tener letras (mínimo 5 caracteres).")]
        [Display(Name = "Nombre completo")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required(ErrorMessage = "Ingrese el nombre de usuario.")]
        [RegularExpression(@"^[a-z0-9._]{4,30}$",
            ErrorMessage = "Use de 4 a 30 caracteres: minúsculas, números, punto o guion bajo.")]
        [Display(Name = "Usuario")]
        public string NombreUsuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "Seleccione un rol.")]
        [Display(Name = "Rol")]
        public int? RolId { get; set; }

        [Required(ErrorMessage = "Ingrese la contraseña.")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)[\x21-\x7E]{8,64}$",
            ErrorMessage = "Mínimo 8 caracteres con mayúscula, minúscula y número (sin espacios ni tildes).")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Clave { get; set; } = string.Empty;

        [Required(ErrorMessage = "Confirme la contraseña.")]
        [Compare(nameof(Clave), ErrorMessage = "Las contraseñas no coinciden.")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmar contraseña")]
        public string ConfirmarClave { get; set; } = string.Empty;
    }
}