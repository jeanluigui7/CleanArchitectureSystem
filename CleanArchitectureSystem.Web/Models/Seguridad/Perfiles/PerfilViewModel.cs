using System.ComponentModel.DataAnnotations;

namespace CleanArchitectureSystem.Web.Models.Seguridad.Perfiles
{
    public class PerfilViewModel
    {
        public int IdPerfil { get; set; }

        [Required]
        [Display(Name = "Descripción del perfil")]
        public string DescripcionPerfil { get; set; } = string.Empty;

        [Display(Name = "Módulo")]
        public int? IdModulo { get; set; }

        public string? NombreModulo { get; set; }
    }
}
