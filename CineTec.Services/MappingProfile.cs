using AutoMapper;
using CineTec.Core.DTOs;
using CineTec.Core.Entities;

namespace CineTec.Services.Mappings
{
    /// <summary>
    /// Perfil de mapeos AutoMapper entre entidades de dominio y DTOs.
    /// </summary>
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Usuario, UsuarioDto>().ReverseMap();
            CreateMap<Usuario, UsuarioAuthDto>();
            CreateMap<Pelicula, PeliculaDto>().ReverseMap();
            CreateMap<CrearPeliculaDto, Pelicula>()
                .ForMember(dest => dest.DuracionMinutos, opt => opt.MapFrom(src => src.GetDuracion()));
            CreateMap<Pelicula, FuncionDto>().ReverseMap();
        }
    }
}
