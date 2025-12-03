using System.ComponentModel.DataAnnotations;

namespace CleanArchitectureSystem.Web.Models.Seguridad.Menus
{
    public class MenuViewModel
    {
        public int IdMenu { get; set; }

        [Required]
        [Display(Name = "Descripción")]
        public string DescripcionMenu { get; set; } = string.Empty;

        [Display(Name = "Menú padre")]
        public int? IdMenuPadre { get; set; }

        [Required]
        [Display(Name = "URL")]
        public string Url { get; set; } = string.Empty;

        [Display(Name = "Ícono")]
        public string? Icono { get; set; }

        [Display(Name = "Badge")]
        public bool Badge { get; set; }

        [Display(Name = "Módulo")]
        public int? IdModulo { get; set; }

        [Display(Name = "Orden")]
        public int? Orden { get; set; }
    }
}
