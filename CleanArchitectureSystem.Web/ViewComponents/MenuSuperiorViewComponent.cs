using CleanArchitectureSystem.Application.Services.Interfaces;
using CleanArchitectureSystem.Web.Models.Seguridad.Menu;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace CleanArchitectureSystem.Web.ViewComponents
{
    public class MenuSuperiorViewComponent : ViewComponent
    {
        private readonly IAutenticacionService _authService;

        public MenuSuperiorViewComponent(IAutenticacionService authService)
        {
            _authService = authService;
        }

        public async Task<IViewComponentResult> InvokeAsync()
        {
            var idUsuarioStr = HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(idUsuarioStr))
                return View(Enumerable.Empty<ModuloConMenusViewModel>());

            int idUsuario = int.Parse(idUsuarioStr);

            var modulos = (await _authService.ObtenerModulosAsync(idUsuario))
                          .Value?.OrderBy(m => m.NombreModulo)
                          .ToList();

            var lista = new List<ModuloConMenusViewModel>();

            foreach (var modulo in modulos)
            {
                var menusDb = await _authService.ObtenerMenusAsync(idUsuario, modulo.IdModulo);

                var menusVm = menusDb
                    .Value?.GroupBy(m => m.IdMenu)            
                    .Select(g => g.First())
                    .Select(m => new MenuItemViewModel
                    {
                        IdMenu = m.IdMenu,
                        DescripcionMenu = m.DescripcionMenu,
                        Url = m.Url,
                        Icono = m.Icono,
                        IdMenuPadre = m.IdMenuPadre,
                        Orden = m.Orden
                    })
                    .OrderBy(m => m.Orden ?? int.MaxValue)
                    .ThenBy(m => m.DescripcionMenu)
                    .ToList();

                if (!menusVm.Any())
                    continue;

                lista.Add(new ModuloConMenusViewModel
                {
                    IdModulo = modulo.IdModulo,
                    NombreModulo = modulo.NombreModulo,
                    Menus = menusVm
                });
            }

            return View(lista);
        }
    }

}
