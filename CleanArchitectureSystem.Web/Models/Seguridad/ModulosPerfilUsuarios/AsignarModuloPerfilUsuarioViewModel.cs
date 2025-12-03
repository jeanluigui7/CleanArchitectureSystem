using System.ComponentModel.DataAnnotations;

namespace CleanArchitectureSystem.Web.Models.Seguridad.ModulosPerfilUsuarios
{
    public class AsignarModuloPerfilUsuarioViewModel
    {
        [Required]
        public int IdUsuario { get; set; }

        [Required]
        [Display(Name = "Perfil")]
        public int IdPerfil { get; set; }

        [Required]
        [Display(Name = "Módulo")]
        public int IdModulo { get; set; }
    }
}
