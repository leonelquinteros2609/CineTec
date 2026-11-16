using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using CineTec.Api.Response;
using CineTec.Core.DTOs.Reporteria;
using CineTec.Services.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CineTec.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportesController : ControllerBase
    {
        private readonly IReportesService _reportesService;
        private readonly IMapper _mapper;

        public ReportesController(IReportesService reportesService, IMapper mapper)
        {
            _reportesService = reportesService;
            _mapper = mapper;
        }

        [HttpGet("dapper/taquilleras")]
        public async Task<IActionResult> GetPeliculasMasTaquilleras([FromQuery] int limit = 10)
        {
            var peliculas = await _reportesService.GetPeliculasTaquillerasAsync(limit);
            var result = _mapper.Map<IEnumerable<PeliculaTaquilleraDto>>(peliculas);
            var response = new ApiResponse<IEnumerable<PeliculaTaquilleraDto>>(result);
            return Ok(response);
        }

        [HttpGet("dapper/ocupacion")]
        public async Task<IActionResult> GetOcupacionFunciones([FromQuery] int limit = 10)
        {
            var ocupacion = await _reportesService.GetOcupacionFuncionesAsync(limit);
            var result = _mapper.Map<IEnumerable<OcupacionFuncionDto>>(ocupacion);
            var response = new ApiResponse<IEnumerable<OcupacionFuncionDto>>(result);
            return Ok(response);
        }
    }
}
