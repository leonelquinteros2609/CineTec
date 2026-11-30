namespace CineTec.Core.DTOs
{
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

    public class CrearPeliculaDto
    {
        public string Titulo { get; set; } = null!;
        public string? Sinopsis { get; set; }
        public int? DuracionMinutos { get; set; }
        public int? DuracionMin { get; set; }
        public string Clasificacion { get; set; } = null!;
        public string Genero { get; set; } = null!;

        public int GetDuracion() => DuracionMinutos ?? DuracionMin ?? 0;
    }
}
