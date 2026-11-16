namespace CineTec.Infrastructure.Queries
{
    public static class Primero
    {
        public static string peliculasMySql = @"
        SELECT id, titulo, sinopsis, duracion_min AS DuracionMin, duracion_min AS DuracionMinutos, clasificacion, genero, estado
        FROM peliculas
        ORDER BY id ASC
        LIMIT @Limit;";
    }
}
