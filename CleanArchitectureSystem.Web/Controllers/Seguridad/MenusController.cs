using AutoMapper;
using CleanArchitectureSystem.Application.Common.DTO.Seguridad.Menus;
using CleanArchitectureSystem.Application.Services.Interface;
using CleanArchitectureSystem.Web.Models.Seguridad.Menus;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace CleanArchitectureSystem.Web.Controllers.Seguridad
{
    [Authorize]
    [Route("Seguridad/[controller]/[action]")]
    public class MenusController : Controller
    {
        private readonly IMenuService _service;
        private readonly IModuloService _moduloService;
        private readonly IMapper _mapper;

        public MenusController(IMenuService service, IModuloService moduloService, IMapper mapper)
        {
            _service = service;
            _moduloService = moduloService;
            _mapper = mapper;
        }

        private int GetUserId()
            => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var lista = await _service.ListarAsync();
            var vm = _mapper.Map<List<MenuViewModel>>(lista.Value);
            return View("~/Views/Seguridad/Menus/Index.cshtml", vm);
        }

        [HttpGet]
        public async Task<IActionResult> Crear()
        {
            await CargarCombos();
            return View("~/Views/Seguridad/Menus/Crear.cshtml",
               new MenuViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(MenuViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await CargarCombos();
                return View("~/Views/Seguridad/Menus/Crear.cshtml", model);
            }

            var dto = _mapper.Map<CrearMenuRequestDto>(model);
            dto.UsuarioCreadorId = GetUserId();

            var id = await _service.CrearAsync(dto);
            if (id is null)
            {
                ModelState.AddModelError(string.Empty, "No se pudo crear el menú.");
                await CargarCombos();
                return View("~/Views/Seguridad/Menus/Crear.cshtml", model);
            }

            TempData["Mensaje"] = "Menú creado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Editar(int id)
        {
            var dto = await _service.ObtenerPorIdAsync(id);
            if (dto is null) return NotFound();

            var vm = _mapper.Map<MenuViewModel>(dto.Value);
            await CargarCombos();
            return View("~/Views/Seguridad/Menus/Editar.cshtml", vm);
        }

        [HttpPost("{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, MenuViewModel model)
        {
            if (id != model.IdMenu) return BadRequest();
            if (!ModelState.IsValid)
            {
                await CargarCombos();
                return View("~/Views/Seguridad/Menus/Editar.cshtml", model);
            }

            var dto = _mapper.Map<ActualizarMenuRequestDto>(model);
            dto.UsuarioEditorId = GetUserId();
            await _service.ActualizarAsync(dto);

            TempData["Mensaje"] = "Menú actualizado.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost("{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Eliminar(int id)
        {
            await _service.EliminarAsync(id, GetUserId());
            TempData["Mensaje"] = "Menú eliminado.";
            return RedirectToAction(nameof(Index));
        }

        private async Task CargarCombos()
        {
            var modulos = await _moduloService.ListarAsync();
            ViewBag.Modulos = modulos.Value!.Select(m => new SelectListItem(m.NombreModulo, m.IdModulo.ToString())).ToList();

            var menus = await _service.ListarAsync();
            ViewBag.MenusPadre = menus.Value!.Select(m => new SelectListItem(m.DescripcionMenu, m.IdMenu.ToString())).ToList();
        }
    }
}
