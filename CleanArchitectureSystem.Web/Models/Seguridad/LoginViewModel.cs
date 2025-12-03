using System.ComponentModel.DataAnnotations;
namespace CleanArchitectureSystem.Web.Models.Seguridad
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El Usuario es obligatorio.")]
        [Display(Name = "Usuario")]
        public string Usuario { get; set; } = string.Empty;

        [Required(ErrorMessage = "La Contraseña es obligatoria.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Contrasena { get; set; } = string.Empty;

        public string? MensajeError { get; set; }
    }
}
