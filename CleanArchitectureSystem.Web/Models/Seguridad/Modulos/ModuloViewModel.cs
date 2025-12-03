using System.ComponentModel.DataAnnotations;

namespace CleanArchitectureSystem.Web.Models.Seguridad.Modulos
{
    public class ModuloViewModel
    {
        public int IdModulo { get; set; }

        [Required]
        [Display(Name = "Nombre del módulo")]
        public string NombreModulo { get; set; } = string.Empty;
    }
}
