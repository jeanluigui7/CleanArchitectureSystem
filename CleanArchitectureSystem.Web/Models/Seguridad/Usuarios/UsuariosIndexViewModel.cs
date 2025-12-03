using CleanArchitectureSystem.Web.Models.Shared;

namespace CleanArchitectureSystem.Web.Models.Seguridad.Usuarios
{
    public class UsuariosIndexViewModel : PaginacionViewModel
    {
        public string? FiltroUsuario { get; set; }
        public string? FiltroNombre { get; set; }
        public string? FiltroCorreo { get; set; }
        public string? FiltroEstatus { get; set; }
        public List<UsuarioViewModel> Usuarios { get; set; } = new();
    }
}
