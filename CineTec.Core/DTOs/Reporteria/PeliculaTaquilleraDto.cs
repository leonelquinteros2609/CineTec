namespace CineTec.Core.DTOs.Reporteria
{
    public class PeliculaTaquilleraDto
    {
        public int PeliculaId { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public int EntradasVendidas { get; set; }
        public decimal TotalRecaudado { get; set; }
    }
}
