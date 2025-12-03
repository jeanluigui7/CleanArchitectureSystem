namespace CleanArchitectureSystem.Web.Models.Seguridad.ModulosPerfilUsuarios
{
    public class ModuloPerfilUsuarioViewModel
    {
        public int IdModuloPerfilUsuario { get; set; }
        public int IdUsuario { get; set; }
        public string Usuario { get; set; } = string.Empty;
        public int IdPerfil { get; set; }
        public string DescripcionPerfil { get; set; } = string.Empty;
        public int IdModulo { get; set; }
        public string NombreModulo { get; set; } = string.Empty;
        public bool Activo { get; set; }
    }
}
