namespace CineTec.Core.QueryFilters
{
    /// <summary>
    /// Filtros de parámetros de consulta para funciones programadas (CU-04).
    /// </summary>
    public class FuncionQueryFilter
    {
        /// <summary>Fecha opcional en formato AAAA-MM-DD (RN-06).</summary>
        public string? Fecha { get; set; }

        /// <summary>Identificador opcional de película.</summary>
        public int? PeliculaId { get; set; }

        /// <summary>Identificador opcional de sala.</summary>
        public int? SalaId { get; set; }
    }
}
