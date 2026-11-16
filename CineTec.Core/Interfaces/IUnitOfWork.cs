using System;
using System.Data;
using System.Threading.Tasks;
using CineTec.Core.Entities;

namespace CineTec.Core.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IUsuarioRepository UsuarioRepository { get; }
        IPeliculaRepository PeliculaRepository { get; }
        IFuncionRepository FuncionRepository { get; }
        IBaseRepository<Compra> CompraRepository { get; }
        IBaseRepository<Entrada> EntradaRepository { get; }
        IBaseRepository<Pago> PagoRepository { get; }
        IBaseRepository<Sala> SalaRepository { get; }
        IBaseRepository<Butaca> ButacaRepository { get; }
        IReportesRepository ReportesRepository { get; }

        void SaveChanges();
        Task SaveChangesAsync();

        // Dapper & Transacciones
        Task BeginTransactionAsync();
        Task CommitAsync();
        Task RollbackAsync();

        IDbConnection? GetDbConnection();
        IDbTransaction? GetDbTransaction();
    }
}
