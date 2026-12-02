
using System.Data;
using System.Data.Common;
using System.Threading;
using Dapper;
using CineTec.Core.Interfaces;

namespace CineTec.Infrastructure.Data
{
    public class DapperContext : IDapperContext
    {
        private readonly IDbConnectionFactory _connFactory;

        private IDbConnection? _ambientConnection;
        private IDbTransaction? _ambientTransaction;

        public DapperContext(IDbConnectionFactory connFactory)
        {
            _connFactory = connFactory;
        }

        public void SetAmbientConnection(
    IDbConnection conn,
    IDbTransaction? tx)
        {
            _ambientConnection = conn;
            _ambientTransaction = tx;
        }

        public void ClearAmbientConnection()
        {
            _ambientConnection = null;
            _ambientTransaction = null;
        }

           private (IDbConnection conn, IDbTransaction? tx, bool owns)
    GetConnAndTx()
        {
            if (_ambientConnection != null)
            {
                return (
                    _ambientConnection,
                    _ambientTransaction,
                    false
                );
            }

            return (
                _connFactory.CreateConnection(),
                null,
                true
            );
        }

        private async Task OpenIfNeededAsync(IDbConnection conn)
        {
            if (conn is DbConnection dbConn)
            {
                if (dbConn.State == ConnectionState.Closed)
                    await dbConn.OpenAsync();
            }
            else if (conn.State == ConnectionState.Closed)
            {
                conn.Open();
            }
        }

        private async Task ReleaseConnectionAsync(
            IDbConnection conn, bool owns)
        {
            if (!owns)
                return;

            if (conn is DbConnection dbConn)
            {
                if (dbConn.State != ConnectionState.Closed)
                    await dbConn.CloseAsync();
            }
            else if (conn.State != ConnectionState.Closed)
            {
                conn.Close();
            }

            conn.Dispose();
        }

        public async Task<IEnumerable<T>> QueryAsync<T>(
            string sql,
            object? param = null,
            CommandType commandType = CommandType.Text)
        {
            var (conn, tx, owns) = GetConnAndTx();

            try
            {
                await OpenIfNeededAsync(conn);

                return await conn.QueryAsync<T>(
                    new CommandDefinition(sql, param, tx,
                        commandType: commandType));
            }
            finally
            {
                await ReleaseConnectionAsync(conn, owns);
            }
        }

        public async Task<T?> QueryFirstOrDefaultAsync<T>(
            string sql,
            object? param = null,
            CommandType commandType = CommandType.Text)
        {
            var (conn, tx, owns) = GetConnAndTx();

            try
            {
                await OpenIfNeededAsync(conn);

                return await conn.QueryFirstOrDefaultAsync<T>(
                    new CommandDefinition(sql, param, tx,
                        commandType: commandType));
            }
            finally
            {
                await ReleaseConnectionAsync(conn, owns);
            }
        }

        public async Task<int> ExecuteAsync(
            string sql,
            object? param = null,
            CommandType commandType = CommandType.Text)
        {
            var (conn, tx, owns) = GetConnAndTx();

            try
            {
                await OpenIfNeededAsync(conn);

                return await conn.ExecuteAsync(
                    new CommandDefinition(sql, param, tx,
                        commandType: commandType));
            }
            finally
            {
                await ReleaseConnectionAsync(conn, owns);
            }
        }

        public async Task<T> ExecuteScalarAsync<T>(
            string sql,
            object? param = null,
            CommandType commandType = CommandType.Text)
        {
            var (conn, tx, owns) = GetConnAndTx();

            try
            {
                await OpenIfNeededAsync(conn);

                var result = await conn.ExecuteScalarAsync<T>(
                    new CommandDefinition(sql, param, tx,
                        commandType: commandType));

                return result!;
            }
            finally
            {
                await ReleaseConnectionAsync(conn, owns);
            }
        }
    }
}
