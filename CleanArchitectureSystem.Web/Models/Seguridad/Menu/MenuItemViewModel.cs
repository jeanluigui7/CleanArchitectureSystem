namespace CleanArchitectureSystem.Web.Models.Seguridad.Menu
{
    public class MenuItemViewModel
    {
        public int IdMenu { get; set; }
        public string DescripcionMenu { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string? Icono { get; set; }
        public int? IdMenuPadre { get; set; }
        public int? Orden { get; set; }
    }

    public class ModuloConMenusViewModel
    {
        public int IdModulo { get; set; }
        public string NombreModulo { get; set; } = string.Empty;
        public List<MenuItemViewModel> Menus { get; set; } = new();
    }
}
