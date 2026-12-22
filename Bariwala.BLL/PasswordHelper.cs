using System.Security.Cryptography;

namespace Bariwala.BLL
{
    // Saves passwords as "salt.hash" so the real password is never in the database
    public static class PasswordHelper
    {
        private const int Iterations = 100000;

        public static string Hash(string password)
        {
            var salt = RandomNumberGenerator.GetBytes(16);
            var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
            return Convert.ToBase64String(salt) + "." + Convert.ToBase64String(hash);
        }

        public static bool Verify(string password, string saved)
        {
            var parts = saved.Split('.');
            var salt = Convert.FromBase64String(parts[0]);
            var hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
            return CryptographicOperations.FixedTimeEquals(hash, Convert.FromBase64String(parts[1]));
        }
    }
}
