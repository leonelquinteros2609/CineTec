
using CineTec.Core.DTOs;
using CineTec.Core.Interfaces;
using CineTec.Infrastructure.Queries;

namespace CineTec.Infrastructure.Repositories
{
    public class ReservaRepository : IReservaRepository
    {
        private readonly IDapperContext _dapper;

        public ReservaRepository(IDapperContext dapper)
        {
            _dapper = dapper;
        }

        public async Task<IEnumerable<ReservaDto>> GetByUsuarioIdAsync(
            int usuarioId)
        {
            return await _dapper.QueryAsync<ReservaDto>(
                ReservaQueries.GetByUsuarioId,
                new { UsuarioId = usuarioId });
        }

        public async Task<ReservaOperacionDto> CreateAsync(
            int usuarioId,
            CrearReservaDto dto)
        {
            if (dto.ButacasIds == null || dto.ButacasIds.Count == 0)
                return Error(400, "Debe seleccionar al menos una butaca.");

            var ids = dto.ButacasIds.Distinct().OrderBy(x => x).ToArray();

            if (ids.Any(x => x <= 0) || ids.Length != dto.ButacasIds.Count)
                return Error(400, "Los identificadores de butacas no son válidos.");

            const string sqlFuncion = @"
                SELECT
                    f.id AS FuncionId,
                    f.sala_id AS SalaId,
                    f.fecha_hora_inicio AS FechaHoraInicio,
                    f.precio_base AS PrecioBase,
                    f.estado AS Estado,
                    p.titulo AS PeliculaTitulo,
                    s.nombre AS SalaNombre
                FROM funciones f
                INNER JOIN peliculas p ON p.id = f.pelicula_id
                INNER JOIN salas s ON s.id = f.sala_id
                WHERE f.id = @FuncionId
                FOR UPDATE;";

            var funcion = await _dapper.QueryFirstOrDefaultAsync<FuncionReservaInfo>(
                sqlFuncion,
                new { dto.FuncionId });

            if (funcion == null)
                return Error(404, "La función no existe.");

            if (funcion.Estado != "Activa" ||
                funcion.FechaHoraInicio <= DateTime.Now)
            {
                return Error(400, "La función no está disponible.");
            }

            // Bloquear las filas de las butacas durante la transacción.
            const string sqlButacas = @"
                SELECT
                    id AS Id,
                    codigo AS Codigo
                FROM butacas
                WHERE sala_id = @SalaId
                  AND id IN @ButacasIds
                ORDER BY id
                FOR UPDATE;";

            var butacas = (await _dapper.QueryAsync<ButacaReservaInfo>(
                sqlButacas,
                new
                {
                    funcion.SalaId,
                    ButacasIds = ids
                })).ToList();

            if (butacas.Count != ids.Length)
                return Error(400, "Una o más butacas no pertenecen a la sala.");

            // Comprobar las entradas que continúan ocupando las butacas.
            const string sqlOcupadas = @"
                SELECT e.butaca_id
                FROM entradas e
                INNER JOIN compras c ON c.id = e.compra_id
                WHERE e.funcion_id = @FuncionId
                  AND e.butaca_id IN @ButacasIds
                  AND e.estado IN ('Reservada', 'Pagada', 'Usada')
                  AND (
                      c.estado = 'Pagada'
                      OR (
                          c.estado = 'Pendiente'
                          AND (
                              c.fecha_expiracion IS NULL
                              OR c.fecha_expiracion > NOW()
                          )
                      )
                  )
                FOR UPDATE;";

            var ocupadas = (await _dapper.QueryAsync<int>(
                sqlOcupadas,
                new
                {
                    FuncionId = dto.FuncionId,
                    ButacasIds = ids
                })).ToList();

            if (ocupadas.Count > 0)
            {
                var codigos = butacas
                    .Where(b => ocupadas.Contains(b.Id))
                    .Select(b => b.Codigo);

                return Error(
                    409,
                    "Butacas no disponibles: " + string.Join(", ", codigos));
            }

            decimal total = funcion.PrecioBase * ids.Length;

            // Crear compra pendiente con expiración de 15 minutos.
            const string sqlCompra = @"
                INSERT INTO compras
                    (usuario_id, funcion_id, total, fecha_expiracion, estado)
                VALUES
                    (@UsuarioId, @FuncionId, @Total,
                     DATE_ADD(NOW(), INTERVAL 15 MINUTE), 'Pendiente');";

            await _dapper.ExecuteAsync(sqlCompra, new
            {
                UsuarioId = usuarioId,
                FuncionId = dto.FuncionId,
                Total = total
            });

            int compraId = await _dapper.ExecuteScalarAsync<int>(
                "SELECT LAST_INSERT_ID();");

            // Registrar cada entrada de la compra.
            const string sqlEntrada = @"
                INSERT INTO entradas
                    (compra_id, funcion_id, butaca_id, precio, codigo_unico, estado)
                VALUES
                    (@CompraId, @FuncionId, @ButacaId,
                     @Precio, @CodigoUnico, 'Reservada');";

            foreach (var butaca in butacas)
            {
                await _dapper.ExecuteAsync(sqlEntrada, new
                {
                    CompraId = compraId,
                    FuncionId = dto.FuncionId,
                    ButacaId = butaca.Id,
                    Precio = funcion.PrecioBase,
                    CodigoUnico = Guid.NewGuid().ToString("N")
                });
            }

            return new ReservaOperacionDto
            {
                Success = true,
                StatusCode = 201,
                Message = "Reserva realizada correctamente.",
                Data = new ReservaCreadaDto
                {
                    CompraId = compraId,
                    FuncionId = funcion.FuncionId,
                    PeliculaTitulo = funcion.PeliculaTitulo,
                    SalaNombre = funcion.SalaNombre,
                    FechaHoraInicio = funcion.FechaHoraInicio,
                    Total = total,
                    Estado = "Pendiente",
                    Butacas = butacas.Select(b => b.Codigo).ToList()
                }
            };
        }

        public async Task<ReservaOperacionDto> CancelAsync(
            int compraId,
            int usuarioId)
        {
            const string sqlCompra = @"
                SELECT
                    id AS CompraId,
                    usuario_id AS UsuarioId,
                    estado AS Estado
                FROM compras
                WHERE id = @CompraId
                FOR UPDATE;";

            var compra = await _dapper.QueryFirstOrDefaultAsync<CompraReservaInfo>(
                sqlCompra,
                new { CompraId = compraId });

            if (compra == null)
                return Error(404, "La reserva no existe.");

            if (compra.UsuarioId != usuarioId)
                return Error(403, "No puedes cancelar una reserva ajena.");

            if (compra.Estado != "Pendiente")
                return Error(400, "La reserva no se encuentra pendiente.");

            const string sqlFecha = @"
                SELECT f.fecha_hora_inicio
                FROM entradas e
                INNER JOIN funciones f ON f.id = e.funcion_id
                WHERE e.compra_id = @CompraId
                ORDER BY f.fecha_hora_inicio
                LIMIT 1
                FOR UPDATE;";

            var fechaInicio = await _dapper.QueryFirstOrDefaultAsync<DateTime?>(
                sqlFecha,
                new { CompraId = compraId });

            if (fechaInicio == null)
                return Error(404, "La reserva no tiene entradas asociadas.");

            if (fechaInicio.Value <= DateTime.Now)
                return Error(400, "La función ya comenzó; no se puede cancelar.");

            await _dapper.ExecuteAsync(
                "UPDATE compras SET estado = 'Cancelada' WHERE id = @CompraId;",
                new { CompraId = compraId });

            await _dapper.ExecuteAsync(
                "UPDATE entradas SET estado = 'Cancelada' WHERE compra_id = @CompraId;",
                new { CompraId = compraId });

            return new ReservaOperacionDto
            {
                Success = true,
                StatusCode = 204,
                Message = "Reserva cancelada correctamente."
            };
        }

        private static ReservaOperacionDto Error(
            int statusCode, string message)
        {
            return new ReservaOperacionDto
            {
                Success = false,
                StatusCode = statusCode,
                Message = message
            };
        }

        private class FuncionReservaInfo
        {
            public int FuncionId { get; set; }
            public int SalaId { get; set; }
            public DateTime FechaHoraInicio { get; set; }
            public decimal PrecioBase { get; set; }
            public string Estado { get; set; } = string.Empty;
            public string PeliculaTitulo { get; set; } = string.Empty;
            public string SalaNombre { get; set; } = string.Empty;
        }

        private class ButacaReservaInfo
        {
            public int Id { get; set; }
            public string Codigo { get; set; } = string.Empty;
        }

        private class CompraReservaInfo
        {
            public int CompraId { get; set; }
            public int UsuarioId { get; set; }
            public string Estado { get; set; } = string.Empty;
        }
    }
}
