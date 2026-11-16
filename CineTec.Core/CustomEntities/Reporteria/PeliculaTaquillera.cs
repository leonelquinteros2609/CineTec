namespace CineTec.Core.CustomEntities.Reporteria
{
    public class PeliculaTaquillera
    {
        public int PeliculaId { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public int EntradasVendidas { get; set; }
        public decimal TotalRecaudado { get; set; }
    }
}
