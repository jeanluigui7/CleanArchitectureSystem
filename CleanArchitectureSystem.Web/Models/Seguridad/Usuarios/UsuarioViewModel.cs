using System.ComponentModel.DataAnnotations;

namespace CleanArchitectureSystem.Web.Models.Seguridad.Usuarios
{
    public class UsuarioViewModel
    {
        public int IdUsuario { get; set; }

        [Display(Name = "Nombre completo")]
        public string NombreCompleto { get; set; } = string.Empty;

        [Display(Name = "Usuario")]
        public string Usuario { get; set; } = string.Empty;

        [Display(Name = "Correo")]
        public string Correo { get; set; } = string.Empty;

        [Display(Name = "Estatus")]
        public string Estatus { get; set; } = string.Empty;

        [Display(Name = "Fecha alta")]
        public DateTime? FechaAlta { get; set; }

        [Display(Name = "Notificar por correo")]
        public bool NotificarPorCorreo { get; set; }
    }
}
