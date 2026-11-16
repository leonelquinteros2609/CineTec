namespace CineTec.Infrastructure.Queries
{
    public static class Reportes
    {
        public static string peliculasTaquillerasMySql = @"
            SELECT p.id AS PeliculaId,
                   p.titulo AS Titulo,
                   COUNT(e.id) AS EntradasVendidas,
                   COALESCE(SUM(e.precio), 0) AS TotalRecaudado
            FROM peliculas p
            INNER JOIN funciones f ON f.pelicula_id = p.id
            INNER JOIN entradas e ON e.funcion_id = f.id
            INNER JOIN compras c ON e.compra_id = c.id
            WHERE c.estado = 'Pagada' AND e.estado != 'Cancelada'
            GROUP BY p.id, p.titulo
            ORDER BY TotalRecaudado DESC, EntradasVendidas DESC
            LIMIT @Limit;";

        public static string ocupacionFuncionesMySql = @"
            SELECT f.id AS FuncionId,
                   p.titulo AS PeliculaTitulo,
                   s.nombre AS SalaNombre,
                   f.fecha_hora_inicio AS FechaHoraInicio,
                   s.capacidad AS TotalButacas,
                   COUNT(CASE WHEN e.estado = 'Pagada' OR (c.estado = 'Pendiente' AND c.fecha_expiracion > NOW()) THEN 1 END) AS ButacasOcupadas,
                   ROUND((COUNT(CASE WHEN e.estado = 'Pagada' OR (c.estado = 'Pendiente' AND c.fecha_expiracion > NOW()) THEN 1 END) / s.capacidad) * 100, 2) AS PorcentajeOcupacion
            FROM funciones f
            INNER JOIN peliculas p ON f.pelicula_id = p.id
            INNER JOIN salas s ON f.sala_id = s.id
            LEFT JOIN entradas e ON e.funcion_id = f.id AND e.estado != 'Cancelada'
            LEFT JOIN compras c ON e.compra_id = c.id
            WHERE f.estado = 'Activa'
            GROUP BY f.id, p.titulo, s.nombre, f.fecha_hora_inicio, s.capacidad
            ORDER BY f.fecha_hora_inicio ASC
            LIMIT @Limit;";
    }
}
