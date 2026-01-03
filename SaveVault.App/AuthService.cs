// SafeVault.App/AuthService.cs
using BCrypt.Net;

namespace SafeVault.App
{
    public class AuthService
    {
        // Passo 2: Hashing della password (Argon2/BCrypt)
        public string HashPassword(string password)
        {
            // Genera un salt automatico e applica l'hashing
            return BCrypt.Net.BCrypt.HashPassword(password);
        }

        // Verifica le credenziali confrontando la password in chiaro con l'hash salvato
        public bool VerifyLogin(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedHash))
                return false;

            return BCrypt.Net.BCrypt.Verify(password, storedHash);
        }
    }
}