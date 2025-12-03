using System.ComponentModel.DataAnnotations;

namespace CleanArchitectureSystem.Web.Models.Seguridad.Usuarios
{
    public class EditarUsuarioViewModel
    {
        public int IdUsuario { get; set; }

        [Required]
        [Display(Name = "Nombre completo")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "Correo")]
        public string Correo { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Estatus")]
        public string Estatus { get; set; } = "A";

        [Display(Name = "Notificar por correo")]
        public bool NotificarPorCorreo { get; set; }
    }
}
