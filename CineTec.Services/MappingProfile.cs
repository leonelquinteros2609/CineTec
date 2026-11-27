using AutoMapper;
using CineTec.Core.DTOs;
using CineTec.Core.Entities;

namespace CineTec.Services.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Usuario, UsuarioDto>().ReverseMap();
            CreateMap<Pelicula, FuncionDto>().ReverseMap();
        }
    }
}