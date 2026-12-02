
using Microsoft.EntityFrameworkCore;
using CineTec.Core.Entities;
using CineTec.Core.Interfaces;
using CineTec.Infrastructure.Data;

namespace CineTec.Infrastructure.Repositories
{
    public class UsuarioRepository :
        BaseRepository<Usuario>, IUsuarioRepository
    {
        public UsuarioRepository(CineTecContext context)
            : base(context)
        {
        }

        public async Task<Usuario?> GetByCorreoAsync(string correo)
        {
            return await _entities.FirstOrDefaultAsync(
                u => u.Correo == correo);
        }
    }
}
