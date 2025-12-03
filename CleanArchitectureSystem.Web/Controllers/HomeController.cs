using CleanArchitectureSystem.Web.Models.Home;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CleanArchitectureSystem.Web.Controllers
{
    [Authorize]
    [ResponseCache(NoStore = true, Location = ResponseCacheLocation.None, Duration = 0)]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            var idUsuario = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var usuario = User.FindFirstValue(ClaimTypes.Name);               
            var nombreCompleto = User.FindFirst("NombreCompleto")?.Value;    
            var correo = User.FindFirstValue(ClaimTypes.Email);
            var perfil = User.FindFirstValue(ClaimTypes.Role);              

            var vm = new HomeIndexViewModel
            {
                Usuario = usuario ?? string.Empty,
                NombreCompleto = nombreCompleto ?? usuario ?? string.Empty,
                Correo = correo,
                Perfil = perfil,
                FechaHoraActual = DateTime.Now
            };

            _logger.LogInformation("Usuario {Usuario} ingresó a Home/Index", usuario);

            return View(vm);
        }
    }
}
