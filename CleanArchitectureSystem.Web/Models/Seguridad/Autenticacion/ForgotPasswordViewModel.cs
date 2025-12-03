using System.ComponentModel.DataAnnotations;

namespace CleanArchitectureSystem.Web.Models.Seguridad.Autenticacion
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "El usuario o correo es obligatorio.")]
        [Display(Name = "Usuario o correo electrónico")]
        [StringLength(100)]
        public string UsuarioOCorreo { get; set; } = string.Empty;
    }
}
