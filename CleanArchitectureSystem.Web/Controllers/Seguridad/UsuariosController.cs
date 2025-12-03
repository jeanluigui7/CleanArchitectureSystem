using AutoMapper;
using CleanArchitectureSystem.Application.Common.DTO.Seguridad.Usuarios;
using CleanArchitectureSystem.Application.Services.Interface;
using CleanArchitectureSystem.Web.Models.Seguridad.Usuarios;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;

namespace CleanArchitectureSystem.Web.Controllers.Seguridad
{
    [Authorize]
    [Route("Seguridad/[controller]/[action]")]
    public class UsuariosController : Controller
    {
        private readonly IUsuarioService _usuarioService;
        private readonly IPerfilService _perfilService;
        private readonly IModuloService _moduloService;
        private readonly IMapper _mapper;
        private readonly ILogger<UsuariosController> _logger;

        public UsuariosController(
            IUsuarioService usuarioService,
            IPerfilService perfilService,
            IModuloService moduloService,
            IMapper mapper,
            ILogger<UsuariosController> logger)
        {
            _usuarioService = usuarioService;
            _perfilService = perfilService;
            _moduloService = moduloService;
            _mapper = mapper;
            _logger = logger;
        }

        private int GetUsuarioActualId()
        {
            var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return string.IsNullOrEmpty(id) ? 0 : int.Parse(id);
        }

        [HttpGet("")]
        public async Task<IActionResult> Index(
            string? FiltroUsuario,
            string? FiltroNombre,
            string? FiltroCorreo,
            string? FiltroEstatus,
            int page = 1,
            int pageSize = 10)
        {
            FiltroUsuario = string.IsNullOrWhiteSpace(FiltroUsuario) ? null : FiltroUsuario.Trim();
            FiltroNombre = string.IsNullOrWhiteSpace(FiltroNombre) ? null : FiltroNombre.Trim();
            FiltroCorreo = string.IsNullOrWhiteSpace(FiltroCorreo) ? null : FiltroCorreo.Trim();
            FiltroEstatus = string.IsNullOrWhiteSpace(FiltroEstatus) ? null : FiltroEstatus.Trim();

            var request = new UsuarioBusquedaPaginadaRequestDto
            {
                Usuario = FiltroUsuario,
                NombreCompleto = FiltroNombre,
                Correo = FiltroCorreo,
                Estatus = FiltroEstatus,
                PageNumber = page,
                PageSize = pageSize
            };

            var result = await _usuarioService.BuscarPaginadoAsync(request);

            if (result.Failure || result.Value is null)
            {
                _logger.LogError("Error al listar usuarios paginados: {Error}", result.Error);

                ModelState.AddModelError(string.Empty,
                    result.Error ?? "Ocurrió un error al obtener la lista de usuarios.");

                return View("~/Views/Seguridad/Usuarios/Index.cshtml",
                    new UsuariosIndexViewModel
                    {
                        FiltroUsuario = FiltroUsuario,
                        FiltroNombre = FiltroNombre,
                        FiltroCorreo = FiltroCorreo,
                        FiltroEstatus = FiltroEstatus,
                        PageNumber = page,
                        PageSize = pageSize,
                        TotalRecords = 0,
                        Usuarios = new List<UsuarioViewModel>()
                    });
            }

            var paged = result.Value;

            var vm = new UsuariosIndexViewModel
            {
                FiltroUsuario = FiltroUsuario,
                FiltroNombre = FiltroNombre,
                FiltroCorreo = FiltroCorreo,
                FiltroEstatus = FiltroEstatus,
                PageNumber = paged.PageNumber,
                PageSize = paged.PageSize,
                TotalRecords = paged.TotalRecords,
                Usuarios = _mapper.Map<List<UsuarioViewModel>>(paged.Items)
            };

            return View("~/Views/Seguridad/Usuarios/Index.cshtml", vm);
        }

        [HttpGet("Crear")]
        public async Task<IActionResult> Crear()
        {
            await CargarCombosPerfilesYModulosAsync();
            return View("~/Views/Seguridad/Usuarios/Crear.cshtml",
                   new CrearUsuarioViewModel());
        }

        [HttpPost("Crear")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Crear(CrearUsuarioViewModel model)
        {
            if (!ModelState.IsValid)
            {
                await CargarCombosPerfilesYModulosAsync();
                return View("~/Views/Seguridad/Usuarios/Crear.cshtml", model);
            }

            var dto = _mapper.Map<CrearUsuarioRequestDto>(model);
            dto.UsuarioCreadorId = GetUsuarioActualId();

            var result = await _usuarioService.CrearAsync(dto);

            if (result.Failure || result.Value <= 0)
            {
                _logger.LogError("Error al crear usuario: {Error}", result.Error);

                ModelState.AddModelError(string.Empty,
                    result.Error ?? "No se pudo crear el usuario.");

                await CargarCombosPerfilesYModulosAsync();
                return View("~/Views/Seguridad/Usuarios/Crear.cshtml", model);
            }

            TempData["Mensaje"] = "Usuario creado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet("Editar/{id:int}")]
        public async Task<IActionResult> Editar(int id)
        {
            var result = await _usuarioService.ObtenerPorIdAsync(id);

            if (result.Failure)
            {
                _logger.LogError("Error al obtener usuario {IdUsuario}: {Error}", id, result.Error);
                return NotFound();
            }

            var usuario = result.Value;
            if (usuario is null)
                return NotFound();

            var vm = _mapper.Map<EditarUsuarioViewModel>(usuario);
            return View("~/Views/Seguridad/Usuarios/Editar.cshtml", vm);
        }

        [HttpPost("Editar/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Editar(int id, EditarUsuarioViewModel model)
        {
            if (id != model.IdUsuario)
                return BadRequest();

            if (!ModelState.IsValid)
                return View("~/Views/Seguridad/Usuarios/Editar.cshtml", model);

            var dto = _mapper.Map<ActualizarUsuarioRequestDto>(model);
            dto.UsuarioEditorId = GetUsuarioActualId();

            var result = await _usuarioService.ActualizarAsync(dto);

            if (result.Failure)
            {
                _logger.LogError("Error al actualizar usuario {IdUsuario}: {Error}", id, result.Error);

                ModelState.AddModelError(string.Empty,
                    result.Error ?? "No se pudo actualizar el usuario.");

                return View("~/Views/Seguridad/Usuarios/Editar.cshtml", model);
            }

            TempData["Mensaje"] = "Usuario actualizado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost("Bloquear/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Bloquear(int id)
        {
            var result = await _usuarioService.BloquearAsync(id, GetUsuarioActualId());

            if (result.Failure)
            {
                _logger.LogError("Error al bloquear usuario {IdUsuario}: {Error}", id, result.Error);
                TempData["Error"] = result.Error ?? "No se pudo bloquear el usuario.";
            }
            else
            {
                TempData["Mensaje"] = "Usuario bloqueado.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost("Desbloquear/{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Desbloquear(int id)
        {
            var result = await _usuarioService.DesbloquearAsync(id, GetUsuarioActualId());

            if (result.Failure)
            {
                _logger.LogError("Error al desbloquear usuario {IdUsuario}: {Error}", id, result.Error);
                TempData["Error"] = result.Error ?? "No se pudo desbloquear el usuario.";
            }
            else
            {
                TempData["Mensaje"] = "Usuario desbloqueado.";
            }

            return RedirectToAction(nameof(Index));
        }

        private async Task CargarCombosPerfilesYModulosAsync()
        {
            var perfilesResult = await _perfilService.ListarAsync();
            var modulosResult = await _moduloService.ListarAsync();

            var perfiles = perfilesResult.Value ?? Enumerable.Empty<CleanArchitectureSystem.Application.Common.DTO.Seguridad.Perfiles.PerfilDto>();
            var modulos = modulosResult.Value ?? Enumerable.Empty<CleanArchitectureSystem.Application.Common.DTO.Seguridad.Modulos.ModuloDto>();

            ViewBag.Perfiles = perfiles
                .Select(p => new SelectListItem(p.DescripcionPerfil, p.IdPerfil.ToString()))
                .ToList();

            ViewBag.Modulos = modulos
                .Select(m => new SelectListItem(m.NombreModulo, m.IdModulo.ToString()))
                .ToList();
        }
    }
}
