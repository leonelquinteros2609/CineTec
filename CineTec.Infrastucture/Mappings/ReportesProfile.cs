using AutoMapper;
using CineTec.Core.CustomEntities.Reporteria;
using CineTec.Core.DTOs.Reporteria;

namespace CineTec.Infrastructure.Mappings
{
    public class ReportesProfile : Profile
    {
        public ReportesProfile()
        {
            CreateMap<PeliculaTaquillera, PeliculaTaquilleraDto>().ReverseMap();
            CreateMap<OcupacionFuncion, OcupacionFuncionDto>().ReverseMap();
        }
    }
}
