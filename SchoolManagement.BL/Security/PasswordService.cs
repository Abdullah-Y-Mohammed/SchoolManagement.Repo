using System.Security.Cryptography;


namespace SchoolManagement.BL.Security
{
    public interface IPasswordService
    {
        string Hash(string password);
        bool Verify(string password, string storedHash);
        bool NeedsRehash(string storedHash);
    }

    /// <summary>
    /// PBKDF2-SHA256. الصيغة المخزنة: v1.{iterations}.{saltBase64}.{hashBase64}
    /// </summary>
    public sealed class Pbkdf2PasswordService : IPasswordService
    {
        private const string Version = "v1";
        private const int SaltSize = 16;
        private const int KeySize = 32;
        private const int Iterations = 600_000;       // توصية OWASP لـ SHA256
        private const int MaxIterations = 5_000_000;  // حماية من قيم مخزنة غير معقولة

        public string Hash(string password)
        {
            ArgumentNullException.ThrowIfNull(password);

            var salt = RandomNumberGenerator.GetBytes(SaltSize);
            var key = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, KeySize);

            return $"{Version}.{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(key)}";
        }

        public bool Verify(string password, string storedHash)
        {
            if (password is null || !TryParse(storedHash, out var iterations, out var salt, out var expected))
                return false;

            var actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }

        /// <summary>هل الهاش مُنشأ بإعدادات أضعف من الحالية؟</summary>
        public bool NeedsRehash(string storedHash) =>
            !TryParse(storedHash, out var iterations, out _, out _) || iterations < Iterations;

        private static bool TryParse(string? storedHash, out int iterations, out byte[] salt, out byte[] key)
        {
            iterations = 0;
            salt = key = [];

            if (string.IsNullOrEmpty(storedHash))
                return false;

            var parts = storedHash.Split('.');

            if (parts.Length != 4 || parts[0] != Version ||
                !int.TryParse(parts[1], out iterations) ||
                iterations <= 0 || iterations > MaxIterations)
                return false;

            try
            {
                salt = Convert.FromBase64String(parts[2]);
                key = Convert.FromBase64String(parts[3]);
            }
            catch (FormatException)
            {
                return false;
            }

            return salt.Length >= SaltSize && key.Length == KeySize;
        }
    }
}
