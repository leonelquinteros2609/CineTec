namespace CineTec.Core.QueryFilters
{
    /// <summary>
    /// Filtros de parámetros de consulta para películas activas en cartelera (CU-03).
    /// </summary>
    public class PeliculaQueryFilter
    {
        /// <summary>Filtro parcial opcional por título.</summary>
        public string? Titulo { get; set; }

        /// <summary>Filtro parcial opcional por género.</summary>
        public string? Genero { get; set; }

        /// <summary>Filtro exacto opcional por clasificación.</summary>
        public string? Clasificacion { get; set; }
    }
}
