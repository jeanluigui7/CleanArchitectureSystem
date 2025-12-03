namespace CleanArchitectureSystem.Web.Models.Home
{
    public class HomeIndexViewModel
    {
        public string Usuario { get; set; } = string.Empty;
        public string NombreCompleto { get; set; } = string.Empty;
        public string? Correo { get; set; }
        public string? Perfil { get; set; }   
        public DateTime FechaHoraActual { get; set; }
    }
}
