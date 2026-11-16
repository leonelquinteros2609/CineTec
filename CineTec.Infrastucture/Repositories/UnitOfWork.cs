using System;
using System.Data;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using CineTec.Core.Entities;
using CineTec.Core.Interfaces;
using CineTec.Infrastructure.Data;

namespace CineTec.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly CineTecContext _context;
        private readonly IDapperContext _dapper;
        private IDbContextTransaction? _efTransaction;

        private IUsuarioRepository? _usuarioRepository;
        private IPeliculaRepository? _peliculaRepository;
        private IFuncionRepository? _funcionRepository;
        private IBaseRepository<Compra>? _compraRepository;
        private IBaseRepository<Entrada>? _entradaRepository;
        private IBaseRepository<Pago>? _pagoRepository;
        private IBaseRepository<Sala>? _salaRepository;
        private IBaseRepository<Butaca>? _butacaRepository;
        private IReportesRepository? _reportesRepository;

        public UnitOfWork(CineTecContext context, IDapperContext dapper)
        {
            _context = context;
            _dapper = dapper;
        }

        public IUsuarioRepository UsuarioRepository =>
            _usuarioRepository ??= new UsuarioRepository(_context);

        public IPeliculaRepository PeliculaRepository =>
            _peliculaRepository ??= new PeliculaRepository(_context, _dapper);

        public IFuncionRepository FuncionRepository =>
            _funcionRepository ??= new FuncionRepository(_context, _dapper);

        public IBaseRepository<Compra> CompraRepository =>
            _compraRepository ??= new BaseRepository<Compra>(_context);

        public IBaseRepository<Entrada> EntradaRepository =>
            _entradaRepository ??= new BaseRepository<Entrada>(_context);

        public IBaseRepository<Pago> PagoRepository =>
            _pagoRepository ??= new BaseRepository<Pago>(_context);

        public IBaseRepository<Sala> SalaRepository =>
            _salaRepository ??= new BaseRepository<Sala>(_context);

        public IBaseRepository<Butaca> ButacaRepository =>
            _butacaRepository ??= new BaseRepository<Butaca>(_context);

        public IReportesRepository ReportesRepository =>
            _reportesRepository ??= new ReportesRepository(_dapper);

        public void SaveChanges()
        {
            _context.SaveChanges();
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        #region Dapper & Transacciones
        public async Task BeginTransactionAsync()
        {
            if (_efTransaction == null)
            {
                _efTransaction = await _context.Database.BeginTransactionAsync();

                // Registrar la conexión/transacción activa en DapperContext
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
                {
                    await _efTransaction.CommitAsync();
                    _efTransaction.Dispose();
                    _efTransaction = null;
                }
            }
            finally
            {
                _dapper.ClearAmbientConnection();
            }
        }

        public async Task RollbackAsync()
        {
            if (_efTransaction != null)
            {
                await _efTransaction.RollbackAsync();
                _efTransaction.Dispose();
                _efTransaction = null;
            }
            _dapper.ClearAmbientConnection();
        }

        public IDbConnection? GetDbConnection()
        {
            return _context.Database.GetDbConnection();
        }

        public IDbTransaction? GetDbTransaction()
        {
            return _efTransaction?.GetDbTransaction();
        }
        #endregion

        public void Dispose()
        {
            if (_context != null)
            {
                _efTransaction?.Dispose();
                _context.Dispose();
            }
        }
    }
}
