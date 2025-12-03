using AutoMapper;
using CleanArchitectureSystem.Application.Common.DTO.Seguridad.Permisos;
using CleanArchitectureSystem.Application.Services.Interface;
using CleanArchitectureSystem.Web.Models.Seguridad.Menus;
using CleanArchitectureSystem.Web.Models.Seguridad.Permisos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace CleanArchitectureSystem.Web.Controllers.Seguridad
{
    [Authorize]
    [Route("Seguridad/[controller]/[action]")]
    public class PermisosController : Controller
    {
        private readonly IPermisoMenuService _permisoService;
        private readonly IPerfilService _perfilService;
        private readonly IMenuService _menuService;
        private readonly IModuloService _moduloService;
        private readonly IMapper _mapper;
        private readonly ILogger<PermisosController> _logger;

        public PermisosController(
            IPermisoMenuService permisoService,
            IPerfilService perfilService,
            IMenuService menuService,
            IModuloService moduloService,
            IMapper mapper,
            ILogger<PermisosController> logger)
        {
            _permisoService = permisoService;
            _perfilService = perfilService;
            _menuService = menuService;
            _moduloService = moduloService;
            _mapper = mapper;
            _logger = logger;
        }

        private int GetUserId()
            => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

        [HttpGet]
        public async Task<IActionResult> SeleccionarPerfil()
        {
            var perfiles = await _perfilService.ListarAsync();

            ViewBag.Perfiles = perfiles.Value?
                .Select(p => new SelectListItem(p.DescripcionPerfil, p.IdPerfil.ToString()))
                .ToList();

            return View("~/Views/Seguridad/Permisos/SeleccionarPerfil.cshtml");
        }

        [HttpGet]
        public async Task<IActionResult> EditarMenus(int idPerfil)
        {
            var perfil = await _perfilService.ObtenerPorIdAsync(idPerfil);
            if (perfil == null)
                return NotFound();

            var permisosResult = await _permisoService.ListarPorPerfilAsync(idPerfil);

            if (permisosResult.Failure)
            {
                _logger.LogError(
                    "Error al obtener permisos para el perfil {PerfilId}: {Error}",
                    idPerfil,
                    permisosResult.Error);

                ModelState.AddModelError(
                    string.Empty,
                    permisosResult.Error ?? "No se pudieron obtener los permisos del perfil.");
            }

            var permisos = permisosResult.Success
                ? (permisosResult.Value ?? Enumerable.Empty<PermisoMenuDto>())
                : Enumerable.Empty<PermisoMenuDto>();

            var menus = await _menuService.ListarAsync();

            var vm = new PermisosPerfilViewModel
            {
                IdPerfil = perfil.Value!.IdPerfil,
                NombrePerfil = perfil.Value!.DescripcionPerfil,
                IdModulo = perfil.Value!.IdModulo,
                NombreModulo = perfil.Value!.NombreModulo,
                MenusDisponibles = _mapper.Map<List<MenuViewModel>>(menus.Value),
                IdsMenusSeleccionados = permisos
                    .Where(p => p.Habilitar)
                    .Select(p => p.IdMenu)
                    .ToList()
            };

            return View("~/Views/Seguridad/Permisos/EditarMenus.cshtml", vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditarMenus(int idPerfil, PermisosPerfilViewModel model)
        {
            if (idPerfil != model.IdPerfil)
                return BadRequest();

            if (!ModelState.IsValid)
            {
                await RellenarViewModelAsync(model);
                return View("~/Views/Seguridad/Permisos/EditarMenus.cshtml", model);
            }

            var request = new AsignarPermisosPerfilRequestDto
            {
                IdPerfil = model.IdPerfil,
                UsuarioEditorId = GetUserId(),
                IdsMenusHabilitados = model.IdsMenusSeleccionados ?? new List<int>()
            };

            try
            {
                await _permisoService.AsignarPermisosAsync(request);

                TempData["Mensaje"] = "Permisos actualizados correctamente.";
                return RedirectToAction( nameof(EditarMenus),new { idPerfil = model.IdPerfil });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Error al guardar permisos para el perfil {PerfilId} por el usuario {UsuarioId}",
                    request.IdPerfil,
                    request.UsuarioEditorId);

                ModelState.AddModelError(
                    string.Empty,
                    "Ocurrió un error al guardar los permisos. Por favor intente nuevamente. " +
                    "Si el problema persiste, contacte al administrador del sistema.");

                await RellenarViewModelAsync(model);

                return View("~/Views/Seguridad/Permisos/EditarMenus.cshtml", model);
            }
        }

        private async Task RellenarViewModelAsync(PermisosPerfilViewModel model)
        {
            var perfil = await _perfilService.ObtenerPorIdAsync(model.IdPerfil);

            var permisosResult = await _permisoService.ListarPorPerfilAsync(model.IdPerfil);
            if (permisosResult.Failure)
            {
                _logger.LogWarning(
                    "No se pudieron recargar permisos para el perfil {PerfilId}: {Error}",
                    model.IdPerfil,
                    permisosResult.Error);
            }

            var permisos = permisosResult.Success
                ? (permisosResult.Value ?? Enumerable.Empty<PermisoMenuDto>())
                : Enumerable.Empty<PermisoMenuDto>();

            var menus = await _menuService.ListarAsync();

            if (perfil != null)
            {
                model.NombrePerfil = perfil.Value!.DescripcionPerfil;
                model.IdModulo = perfil.Value!.IdModulo;
                model.NombreModulo = perfil.Value!.NombreModulo;
            }

            model.MenusDisponibles = _mapper.Map<List<MenuViewModel>>(menus.Value);

            if (model.IdsMenusSeleccionados == null || !model.IdsMenusSeleccionados.Any())
            {
                model.IdsMenusSeleccionados = permisos
                    .Where(p => p.Habilitar)
                    .Select(p => p.IdMenu)
                    .ToList();
            }
        }
    }
}
