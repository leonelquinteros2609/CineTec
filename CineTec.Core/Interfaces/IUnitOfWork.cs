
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

        IBaseRepository<Sala> SalaRepository { get; }

        IBaseRepository<Butaca> ButacaRepository { get; }

        void SaveChanges();

        Task SaveChangesAsync();

        Task BeginTransactionAsync();

        Task CommitAsync();

        Task RollbackAsync();

        IDbConnection? GetDbConnection();

        IDbTransaction? GetDbTransaction();

        IReservaRepository ReservaRepository { get; }
    }
}
