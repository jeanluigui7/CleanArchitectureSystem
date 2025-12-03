using AutoMapper;
using CleanArchitectureSystem.Application.Common.DTO.Seguridad.Modulos;
using CleanArchitectureSystem.Application.Services.Interface;
using CleanArchitectureSystem.Web.Models.Seguridad.Modulos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CleanArchitectureSystem.Web.Controllers.Seguridad
{
    [Authorize]
    [Route("Seguridad/[controller]/[action]")]
    public class ModulosController : Controller
    {
        private readonly IModuloService _service;
        private readonly IMapper _mapper;

        public ModulosController(IModuloService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        private int GetUserId()
            => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var result = await _service.ListarAsync();

            if (result.Failure)
            {
                TempData["Error"] = result.Error;
                return View("~/Views/Seguridad/Modulos/Index.cshtml", new List<ModuloViewModel>());
            }

            var vm = _mapper.Map<List<ModuloViewModel>>(result.Value);
            return View("~/Views/Seguridad/Modulos/Index.cshtml", vm);
        }

        [HttpGet("Crear")]
        public IActionResult Crear()
        {
            return View("~/Views/Seguridad/Modulos/Crear.cshtml", new ModuloViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(ModuloViewModel model)
        {
            if (!ModelState.IsValid)
                return View("~/Views/Seguridad/Modulos/Crear.cshtml", model);

            var dto = _mapper.Map<CrearModuloRequestDto>(model);
            dto.UsuarioCreadorId = GetUserId();

            var result = await _service.CrearAsync(dto);

            if (result.Failure)
            {
                ModelState.AddModelError(string.Empty, result.Error!);
                return View("~/Views/Seguridad/Modulos/Crear.cshtml", model);
            }

            TempData["Mensaje"] = "Módulo creado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Editar(int id)
        {
            var result = await _service.ObtenerPorIdAsync(id);

            if (result.Failure || result.Value is null)
                return NotFound();

            var vm = _mapper.Map<ModuloViewModel>(result.Value);
            return View("~/Views/Seguridad/Modulos/Editar.cshtml", vm);
        }

        [HttpPost("{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, ModuloViewModel model)
        {
            if (id != model.IdModulo) return BadRequest();
            if (!ModelState.IsValid) return View("~/Views/Seguridad/Modulos/Editar.cshtml", model);

            var dto = _mapper.Map<ActualizarModuloRequestDto>(model);
            dto.UsuarioEditorId = GetUserId();

            var result = await _service.ActualizarAsync(dto);

            if (result.Failure)
            {
                ModelState.AddModelError(string.Empty, result.Error!);
                return View("~/Views/Seguridad/Modulos/Editar.cshtml", model);
            }

            TempData["Mensaje"] = "Módulo actualizado.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost("{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            var result = await _service.EliminarAsync(id, GetUserId());

            if (result.Failure)
            {
                TempData["Error"] = result.Error!;
            }
            else
            {
                TempData["Mensaje"] = "Módulo eliminado.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
