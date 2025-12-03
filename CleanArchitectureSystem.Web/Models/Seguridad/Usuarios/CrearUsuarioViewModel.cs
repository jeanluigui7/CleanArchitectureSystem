using System.ComponentModel.DataAnnotations;

namespace CleanArchitectureSystem.Web.Models.Seguridad.Usuarios
{
    public class CrearUsuarioViewModel
    {
        [Required]
        [Display(Name = "Nombre completo")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Usuario")]
        public string Usuario { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [Display(Name = "Correo")]
        public string Correo { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Contrasena { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Perfil")]
        public int IdPerfil { get; set; }

        [Required]
        [Display(Name = "Módulo")]
        public int IdModulo { get; set; }

        [Display(Name = "Notificar por correo")]
        public bool NotificarPorCorreo { get; set; }
    }
}
