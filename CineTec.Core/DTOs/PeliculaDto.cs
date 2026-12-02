namespace CineTec.Core.DTOs
{
    /// <summary>
    /// Representación pública de una película en cartelera (CU-03 / CU-09).
    /// </summary>
    public class PeliculaDto
    {
        public int Id { get; set; }
        public string Titulo { get; set; } = null!;
        public string? Sinopsis { get; set; }
        public int DuracionMinutos { get; set; }
        public int DuracionMin => DuracionMinutos;
        public string Clasificacion { get; set; } = null!;
        public string Genero { get; set; } = null!;
        public string Estado { get; set; } = "Activa";
    }

    /// <summary>
    /// Datos de entrada para crear o editar una película (CU-09).
    /// </summary>
    public class CrearPeliculaDto
    {
        /// <summary>Título de la película (obligatorio).</summary>
        public string Titulo { get; set; } = null!;

        /// <summary>Resumen argumental opcional.</summary>
        public string? Sinopsis { get; set; }

        /// <summary>Duración en minutos (puede enviarse en duracionMinutos o duracionMin).</summary>
        public int? DuracionMinutos { get; set; }

        /// <summary>Alias alternativo para duración en minutos.</summary>
        public int? DuracionMin { get; set; }

        /// <summary>Clasificación por edad (ej. ATP, PG-13, +13, +16).</summary>
        public string Clasificacion { get; set; } = null!;

        /// <summary>Género cinematográfico (ej. Ciencia Ficción, Drama, Comedia).</summary>
        public string Genero { get; set; } = null!;

        public int GetDuracion() => DuracionMinutos ?? DuracionMin ?? 0;
    }
}
