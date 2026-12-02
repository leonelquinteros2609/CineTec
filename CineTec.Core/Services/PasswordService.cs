
using CineTec.Core.CustomEntities;
using CineTec.Core.Interfaces;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace CineTec.Core.Services
{
    public class PasswordService : IPasswordService
    {
        private readonly PasswordOptions _options;

        public PasswordService(IOptions<PasswordOptions> options)
        {
            _options = options.Value;
        }

        public string Hash(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(
                _options.SaltSize);

            byte[] key = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                _options.Iterations,
                HashAlgorithmName.SHA256,
                _options.KeySize
            );

            string saltBase64 = Convert.ToBase64String(salt);
            string keyBase64 = Convert.ToBase64String(key);

            return $"{_options.Iterations}.{saltBase64}.{keyBase64}";
        }

        public bool Check(string hash, string password)
        {
            if (string.IsNullOrWhiteSpace(hash))
                return false;

            var parts = hash.Split('.');

            // Compatibilidad temporal con contraseñas antiguas
            // almacenadas en texto plano.
            if (parts.Length != 3)
            {
                byte[] stored = Encoding.UTF8.GetBytes(hash);
                byte[] supplied = Encoding.UTF8.GetBytes(password);

                return stored.Length == supplied.Length &&
                    CryptographicOperations.FixedTimeEquals(
                        stored, supplied);
            }

            if (!int.TryParse(parts[0], out int iterations))
                return false;

            try
            {
                byte[] salt = Convert.FromBase64String(parts[1]);
                byte[] key = Convert.FromBase64String(parts[2]);

                byte[] keyToCheck = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    iterations,
                    HashAlgorithmName.SHA256,
                    key.Length
                );

                return CryptographicOperations.FixedTimeEquals(
                    keyToCheck, key);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
