using CineTec.Core.DTOs;
using CineTec.Core.Entities;
using CineTec.Core.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Threading.Tasks;

namespace CineTec.Services
{
    public class UsuarioService : AuthService
    {
        public UsuarioService(IUnitOfWork unitOfWork, IConfiguration configuration) : base(unitOfWork, configuration)
        {
        }
    }
}
