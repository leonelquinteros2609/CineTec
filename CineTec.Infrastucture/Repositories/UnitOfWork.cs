
using System.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using CineTec.Core.Entities;
using CineTec.Core.Interfaces;
using CineTec.Infrastructure.Data;

namespace CineTec.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private IReservaRepository? _reservaRepository;
        public IReservaRepository ReservaRepository =>
    _reservaRepository ??= new ReservaRepository(_dapper);
        private readonly CineTecContext _context;
        private readonly IDapperContext _dapper;

        private IDbContextTransaction? _efTransaction;

        private IUsuarioRepository? _usuarioRepository;
        private IPeliculaRepository? _peliculaRepository;
        private IFuncionRepository? _funcionRepository;
        private IBaseRepository<Sala>? _salaRepository;
        private IBaseRepository<Butaca>? _butacaRepository;

        public UnitOfWork(
            CineTecContext context,
            IDapperContext dapper)
        {
            _context = context;
            _dapper = dapper;
        }

        public IUsuarioRepository UsuarioRepository =>
            _usuarioRepository ??=
                new UsuarioRepository(_context);

        public IPeliculaRepository PeliculaRepository =>
            _peliculaRepository ??=
                new PeliculaRepository(_context);

        public IFuncionRepository FuncionRepository =>
            _funcionRepository ??=
                new FuncionRepository(_context);

        public IBaseRepository<Sala> SalaRepository =>
            _salaRepository ??=
                new BaseRepository<Sala>(_context);

        public IBaseRepository<Butaca> ButacaRepository =>
            _butacaRepository ??=
                new BaseRepository<Butaca>(_context);

        public void SaveChanges()
        {
            _context.SaveChanges();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task BeginTransactionAsync()
        {
            if (_efTransaction == null)
            {
                _efTransaction =
                    await _context.Database.BeginTransactionAsync();

                var conn = _context.Database.GetDbConnection();
                var tx = _efTransaction.GetDbTransaction();

                _dapper.SetAmbientConnection(conn, tx);
            }
        }

        public async Task CommitAsync()
        {
            try
            {
                await _context.SaveChangesAsync();

                if (_efTransaction != null)
                    await _efTransaction.CommitAsync();
            }
            catch
            {
                if (_efTransaction != null)
                    await _efTransaction.RollbackAsync();

                throw;
            }
            finally
            {
                _efTransaction?.Dispose();
                _efTransaction = null;
                _dapper.ClearAmbientConnection();
            }
        }

        public async Task RollbackAsync()
        {
            try
            {
                if (_efTransaction != null)
                    await _efTransaction.RollbackAsync();
            }
            finally
            {
                _efTransaction?.Dispose();
                _efTransaction = null;
                _dapper.ClearAmbientConnection();
            }
        }

        public IDbConnection? GetDbConnection()
        {
            return _context.Database.GetDbConnection();
        }

        public IDbTransaction? GetDbTransaction()
        {
            return _efTransaction?.GetDbTransaction();
        }

        public void Dispose()
        {
            _efTransaction?.Dispose();
            _dapper.ClearAmbientConnection();
            _context.Dispose();
        }
    }
}
