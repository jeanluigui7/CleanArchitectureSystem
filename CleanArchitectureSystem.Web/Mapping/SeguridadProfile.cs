using AutoMapper;
using CleanArchitectureSystem.Application.Common.DTO.Autenticacion.Request;
using CleanArchitectureSystem.Application.Common.DTO.Seguridad.Menus;
using CleanArchitectureSystem.Application.Common.DTO.Seguridad.Modulos;
using CleanArchitectureSystem.Application.Common.DTO.Seguridad.ModulosPerfilUsuarios;
using CleanArchitectureSystem.Application.Common.DTO.Seguridad.Perfiles;
using CleanArchitectureSystem.Web.Models.Seguridad;
using CleanArchitectureSystem.Web.Models.Seguridad.Menus;
using CleanArchitectureSystem.Web.Models.Seguridad.Modulos;
using CleanArchitectureSystem.Web.Models.Seguridad.ModulosPerfilUsuarios;
using CleanArchitectureSystem.Web.Models.Seguridad.Perfiles;

namespace CleanArchitectureSystem.Web.Mapping
{
    public class SeguridadProfile : Profile
    {
        public SeguridadProfile()
        {
            // Autenticacion
            CreateMap<LoginViewModel, LoginRequestDto>()
             .ForMember(d => d.Usuario, o => o.MapFrom(s => s.Usuario))
             .ForMember(d => d.Contrasena, o => o.MapFrom(s => s.Contrasena));

            // Módulos
            CreateMap<ModuloDto, ModuloViewModel>().ReverseMap();
            CreateMap<ModuloViewModel, CrearModuloRequestDto>();
            CreateMap<ModuloViewModel, ActualizarModuloRequestDto>();

            // Perfiles
            CreateMap<PerfilDto, PerfilViewModel>().ReverseMap();
            CreateMap<PerfilViewModel, CrearPerfilRequestDto>();
            CreateMap<PerfilViewModel, ActualizarPerfilRequestDto>();

            // Menús
            CreateMap<MenuDto, MenuViewModel>().ReverseMap();
            CreateMap<MenuViewModel, CrearMenuRequestDto>();
            CreateMap<MenuViewModel, ActualizarMenuRequestDto>();

            // Permisos perfiles
            CreateMap<MenuDto, MenuViewModel>();

            // ModuloPerfilUsuario
            CreateMap<ModuloPerfilUsuarioDto, ModuloPerfilUsuarioViewModel>();
        }
    }
}
