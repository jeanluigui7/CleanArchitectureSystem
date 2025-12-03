
using CleanArchitectureSystem.Web.Models.Seguridad.Menus;

namespace CleanArchitectureSystem.Web.Models.Seguridad.Permisos
{
    public class PermisosPerfilViewModel
    {
        public int IdPerfil { get; set; }
        public string NombrePerfil { get; set; } = string.Empty;
        public int? IdModulo { get; set; }
        public string? NombreModulo { get; set; }
        public List<MenuViewModel> MenusDisponibles { get; set; } = new();
        public List<int> IdsMenusSeleccionados { get; set; } = new();
    }
}
