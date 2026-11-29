
using System.Data;
using Microsoft.Extensions.Configuration;
using MySqlConnector;
using CineTec.Core.Interfaces;

namespace CineTec.Infrastructure.Repositories
{
    public class DbConnectionFactory : IDbConnectionFactory
    {
        private readonly string _mySqlConn;

        public DbConnectionFactory(IConfiguration config)
        {
            _mySqlConn = config.GetConnectionString("ConnectionMySql")
                ?? throw new InvalidOperationException(
                    "No se encontró ConnectionMySql en la configuración.");
        }

        public IDbConnection CreateConnection()
        {
            return new MySqlConnection(_mySqlConn);
        }
    }
}
