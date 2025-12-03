using AutoMapper;
using CleanArchitectureSystem.Application.Common.DTO.Seguridad.Usuarios;
using CleanArchitectureSystem.Web.Models.Seguridad.Usuarios;

namespace CleanArchitectureSystem.Web.Mapping
{
    public class UsuarioProfile : Profile
    {
        public UsuarioProfile()
        {
            CreateMap<UsuarioDto, UsuarioViewModel>();

            CreateMap<CrearUsuarioViewModel, CrearUsuarioRequestDto>()
                .ForMember(d => d.ContrasenaPlano, o => o.MapFrom(s => s.Contrasena));

            CreateMap<UsuarioDto, EditarUsuarioViewModel>();

            CreateMap<EditarUsuarioViewModel, ActualizarUsuarioRequestDto>();
        }
    }
}
