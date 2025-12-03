using AutoMapper;
using CleanArchitectureSystem.Application.Common.DTO.Seguridad.ModulosPerfilUsuarios;
using CleanArchitectureSystem.Application.Services.Interface;
using CleanArchitectureSystem.Web.Models.Seguridad.ModulosPerfilUsuarios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace CleanArchitectureSystem.Web.Controllers.Seguridad
{
    [Authorize]
    [Route("Seguridad/[controller]/[action]")]
    public class ModulosPerfilUsuariosController : Controller
    {
        private readonly IModuloPerfilUsuarioService _service;
        private readonly IUsuarioService _usuarioService;
        private readonly IPerfilService _perfilService;
        private readonly IModuloService _moduloService;
        private readonly IMapper _mapper;
        private readonly ILogger<ModulosPerfilUsuariosController> _logger;

        public ModulosPerfilUsuariosController(
            IModuloPerfilUsuarioService service,
            IUsuarioService usuarioService,
            IPerfilService perfilService,
            IModuloService moduloService,
            IMapper mapper,
            ILogger<ModulosPerfilUsuariosController> logger)
        {
            _service = service;
            _usuarioService = usuarioService;
            _perfilService = perfilService;
            _moduloService = moduloService;
            _mapper = mapper;
            _logger = logger;
        }

        private int GetUserId()
            => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

        [HttpGet]
        public async Task<IActionResult> Index(int? idUsuario)
        {
            if (idUsuario is null || idUsuario <= 0)
            {
                return RedirectToAction("Index", "Usuarios");
            }

            var usuarioResult = await _usuarioService.ObtenerPorIdAsync(idUsuario.Value);
            if (usuarioResult.Failure || usuarioResult.Value is null)
            {
                _logger.LogError(
                    "No se pudo obtener el usuario {IdUsuario}: {Error}",
                    idUsuario, usuarioResult.Error);

                return NotFound();
            }

            ViewBag.UsuarioNombre = usuarioResult.Value.Usuario;
            ViewBag.IdUsuario = idUsuario.Value;

            var asignacionesResult = await _service.ListarPorUsuarioAsync(idUsuario.Value);

            if (asignacionesResult.Failure)
            {
                _logger.LogError(
                    "Error al listar módulos/perfiles de usuario {IdUsuario}: {Error}",
                    idUsuario, asignacionesResult.Error);

                TempData["Error"] = asignacionesResult.Error
                    ?? "No se pudieron obtener las asignaciones.";
                return View(
                    "~/Views/Seguridad/ModulosPerfilUsuarios/Index.cshtml",
                    new List<ModuloPerfilUsuarioViewModel>());
            }

            var vm = _mapper.Map<List<ModuloPerfilUsuarioViewModel>>(
                asignacionesResult.Value ?? Enumerable.Empty<ModuloPerfilUsuarioDto>());

            return View("~/Views/Seguridad/ModulosPerfilUsuarios/Index.cshtml", vm);
        }

        [HttpGet]
        public async Task<IActionResult> Asignar(int idUsuario)
        {
            var usuarioResult = await _usuarioService.ObtenerPorIdAsync(idUsuario);
            if (usuarioResult.Failure || usuarioResult.Value is null)
            {
                _logger.LogError(
                    "No se pudo obtener usuario {IdUsuario} para asignar módulos/perfiles: {Error}",
                    idUsuario, usuarioResult.Error);

                return NotFound();
            }

            var perfilesResult = await _perfilService.ListarAsync();
            if (perfilesResult.Failure)
            {
                _logger.LogError("Error al listar perfiles: {Error}", perfilesResult.Error);
                TempData["Error"] = perfilesResult.Error ?? "No se pudieron cargar los perfiles.";
            }

            var modulosResult = await _moduloService.ListarAsync();
            if (modulosResult.Failure)
            {
                _logger.LogError("Error al listar módulos: {Error}", modulosResult.Error);
                TempData["Error"] = modulosResult.Error ?? "No se pudieron cargar los módulos.";
            }

            var perfiles = perfilesResult.Value ?? Enumerable.Empty<CleanArchitectureSystem.Application.Common.DTO.Seguridad.Perfiles.PerfilDto>();
            var modulos = modulosResult.Value ?? Enumerable.Empty<CleanArchitectureSystem.Application.Common.DTO.Seguridad.Modulos.ModuloDto>();

            ViewBag.Perfiles = perfiles
                .Select(p => new SelectListItem(p.DescripcionPerfil, p.IdPerfil.ToString()))
                .ToList();

            ViewBag.Modulos = modulos
                .Select(m => new SelectListItem(m.NombreModulo, m.IdModulo.ToString()))
                .ToList();

            ViewBag.UsuarioNombre = usuarioResult.Value.Usuario;

            return View(
                "~/Views/Seguridad/ModulosPerfilUsuarios/Asignar.cshtml",
                new AsignarModuloPerfilUsuarioViewModel { IdUsuario = idUsuario });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Asignar(AsignarModuloPerfilUsuarioViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await CargarCombosAsync(model.IdUsuario);
                return View("~/Views/Seguridad/ModulosPerfilUsuarios/Asignar.cshtml", model);
            }

            var request = new AsignarModuloPerfilUsuarioRequestDto
            {
                IdUsuario = model.IdUsuario,
                IdPerfil = model.IdPerfil,
                IdModulo = model.IdModulo,
                Activo = true,
                UsuarioEditorId = GetUserId()
            };

            var result = await _service.AsignarAsync(request);

            if (result.Failure)
            {
                ModelState.AddModelError(string.Empty, result.Error ?? "Error al asignar.");
                await CargarCombosAsync(model.IdUsuario);
                TempData["Mensaje"] = result.Error;
                return View("~/Views/Seguridad/ModulosPerfilUsuarios/Asignar.cshtml", model);
            }

            TempData["Mensaje"] = "Asignación registrada.";
            return RedirectToAction(nameof(Index), new { idUsuario = model.IdUsuario });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Desactivar(int id, int idUsuario)
        {
            var result = await _service.DesactivarAsync(id, GetUserId());

            if (result.Failure)
            {
                TempData["Error"] = result.Error ?? "No se pudo desactivar la asignación.";
            }
            else
            {
                TempData["Mensaje"] = "Asignación desactivada.";
            }

            return RedirectToAction(nameof(Index), new { idUsuario });
        }

        private async Task CargarCombosAsync(int idUsuario)
        {
            var perfilesResult = await _perfilService.ListarAsync();
            var modulosResult = await _moduloService.ListarAsync();
            var usuarioResult = await _usuarioService.ObtenerPorIdAsync(idUsuario);

            var perfiles = perfilesResult.Value ?? Enumerable.Empty<CleanArchitectureSystem.Application.Common.DTO.Seguridad.Perfiles.PerfilDto>();
            var modulos = modulosResult.Value ?? Enumerable.Empty<CleanArchitectureSystem.Application.Common.DTO.Seguridad.Modulos.ModuloDto>();

            ViewBag.Perfiles = perfiles
                .Select(p => new SelectListItem(p.DescripcionPerfil, p.IdPerfil.ToString()))
                .ToList();

            ViewBag.Modulos = modulos
                .Select(m => new SelectListItem(m.NombreModulo, m.IdModulo.ToString()))
                .ToList();

            if (usuarioResult.Success && usuarioResult.Value != null)
            {
                ViewBag.UsuarioNombre = usuarioResult.Value.Usuario;
            }
        }
    }
}
