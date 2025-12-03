using AutoMapper;
using CleanArchitectureSystem.Application.Common.DTO.Seguridad.Perfiles;
using CleanArchitectureSystem.Application.Common.Models;
using CleanArchitectureSystem.Application.Services.Interface;
using CleanArchitectureSystem.Web.Models.Seguridad.Perfiles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace CleanArchitectureSystem.Web.Controllers.Seguridad
{
    [Authorize]
    [Route("Seguridad/[controller]/[action]")]
    public class PerfilesController : Controller
    {
        private readonly IPerfilService _service;
        private readonly IModuloService _moduloService;
        private readonly IMapper _mapper;
        private readonly ILogger<PerfilesController> _logger;

        public PerfilesController(
            IPerfilService service,
            IModuloService moduloService,
            IMapper mapper,
            ILogger<PerfilesController> logger)
        {
            _service = service;
            _moduloService = moduloService;
            _mapper = mapper;
            _logger = logger;
        }

        private int GetUserId()
        {
            var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return string.IsNullOrEmpty(id) ? 0 : int.Parse(id);
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var result = await _service.ListarAsync();

            if (result.Failure)
            {
                _logger.LogError("Error al listar perfiles: {Error}", result.Error);
                ModelState.AddModelError(string.Empty,
                    result.Error ?? "Ocurrió un error al obtener la lista de perfiles.");

                return View("~/Views/Seguridad/Perfiles/Index.cshtml", new List<PerfilViewModel>());
            }

            var lista = result.Value ?? Enumerable.Empty<PerfilDto>();
            var vm = _mapper.Map<List<PerfilViewModel>>(lista);

            return View("~/Views/Seguridad/Perfiles/Index.cshtml", vm);
        }

        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            await CargarModulosCombo();
            return View("~/Views/Seguridad/Perfiles/Crear.cshtml", new PerfilViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(PerfilViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await CargarModulosCombo();
                return View("~/Views/Seguridad/Perfiles/Crear.cshtml", model);
            }

            var dto = _mapper.Map<CrearPerfilRequestDto>(model);
            dto.UsuarioCreadorId = GetUserId();

            var result = await _service.CrearAsync(dto);

            if (result.Failure || result.Value <= 0)
            {
                _logger.LogError("Error al crear perfil: {Error}", result.Error);

                ModelState.AddModelError(string.Empty,
                    result.Error ?? "No se pudo crear el perfil.");

                await CargarModulosCombo();
                return View("~/Views/Seguridad/Perfiles/Crear.cshtml", model);
            }

            TempData["Mensaje"] = "Perfil creado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Editar(int id)
        {
            var result = await _service.ObtenerPorIdAsync(id);

            if (result.Failure)
            {
                _logger.LogError("Error al obtener perfil {PerfilId}: {Error}", id, result.Error);
                return NotFound();
            }

            var dto = result.Value;
            if (dto is null)
                return NotFound();

            var vm = _mapper.Map<PerfilViewModel>(dto);
            await CargarModulosCombo();

            return View("~/Views/Seguridad/Perfiles/Editar.cshtml", vm);
        }

        [HttpPost("{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, PerfilViewModel model)
        {
            if (id != model.IdPerfil)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                await CargarModulosCombo();
                return View("~/Views/Seguridad/Perfiles/Editar.cshtml", model);
            }

            var dto = _mapper.Map<ActualizarPerfilRequestDto>(model);
            dto.UsuarioEditorId = GetUserId();

            var result = await _service.ActualizarAsync(dto);

            if (result.Failure)
            {
                _logger.LogError("Error al actualizar perfil {PerfilId}: {Error}", id, result.Error);

                ModelState.AddModelError(string.Empty,
                    result.Error ?? "No se pudo actualizar el perfil.");

                await CargarModulosCombo();
                return View("~/Views/Seguridad/Perfiles/Editar.cshtml", model);
            }

            TempData["Mensaje"] = "Perfil actualizado.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost("{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var result = await _service.EliminarAsync(id, GetUserId());

            if (result.Failure)
            {
                _logger.LogError("Error al eliminar perfil {PerfilId}: {Error}", id, result.Error);
                TempData["Error"] = result.Error ?? "No se pudo eliminar el perfil.";
            }
            else
            {
                TempData["Mensaje"] = "Perfil eliminado.";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task CargarModulosCombo()
        {
            var modulos = await _moduloService.ListarAsync();

            ViewBag.Modulos = modulos.Value?
                .Select(m => new SelectListItem(m.NombreModulo, m.IdModulo.ToString()))
                .ToList();
        }
    }
}
