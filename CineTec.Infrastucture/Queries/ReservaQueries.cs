using System;
using System.Collections.Generic;
using System.Text;


namespace CineTec.Infrastructure.Queries
{
    public static class ReservaQueries
    {
        public static string GetByUsuarioId = @"
            SELECT
                c.id AS CompraId,
                c.fecha_compra AS FechaCompra,
                c.total AS Total,
                c.estado AS Estado,
                e.funcion_id AS FuncionId,
                p.titulo AS PeliculaTitulo,
                s.nombre AS SalaNombre,
                f.fecha_hora_inicio AS FechaHoraInicio,
                f.fecha_hora_fin AS FechaHoraFin,
                GROUP_CONCAT(
                    DISTINCT b.codigo
                    ORDER BY b.fila, b.columna
                    SEPARATOR ', '
                ) AS Butacas
            FROM compras c
            INNER JOIN entradas e ON e.compra_id = c.id
            INNER JOIN funciones f ON f.id = e.funcion_id
            INNER JOIN peliculas p ON p.id = f.pelicula_id
            INNER JOIN salas s ON s.id = f.sala_id
            INNER JOIN butacas b ON b.id = e.butaca_id
            WHERE c.usuario_id = @UsuarioId
            GROUP BY
                c.id,
                c.fecha_compra,
                c.total,
                c.estado,
                e.funcion_id,
                p.titulo,
                s.nombre,
                f.fecha_hora_inicio,
                f.fecha_hora_fin
            ORDER BY c.fecha_compra DESC;
        ";
    }
}

