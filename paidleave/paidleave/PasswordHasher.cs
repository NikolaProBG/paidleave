using System;
using System.Security.Cryptography;

namespace paidleave
{
    // Хеширане на пароли с PBKDF2 (SHA-256).
    // Във файла с данни се пазят само солта и хешът, а не самата парола.
    public static class PasswordHasher
    {
        private const int SaltSize = 16;        // байтове
        private const int HashSize = 32;        // байтове
        private const int Iterations = 100_000; // забавя опитите за налучкване

        // Нова случайна сол за всеки потребител, за да не съвпадат хешовете на еднакви пароли.
        public static string NewSalt()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(SaltSize));
        }

        public static string Hash(string password, string salt)
        {
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                Convert.FromBase64String(salt),
                Iterations,
                HashAlgorithmName.SHA256,
                HashSize);

            return Convert.ToBase64String(hash);
        }

        public static bool Verify(string password, string salt, string expectedHash)
        {
            if (string.IsNullOrEmpty(salt) || string.IsNullOrEmpty(expectedHash))
            {
                return false;
            }

            try
            {
                byte[] actual = Convert.FromBase64String(Hash(password, salt));
                byte[] expected = Convert.FromBase64String(expectedHash);

                // Сравнение за постоянно време, за да не издава колко символа съвпадат.
                return CryptographicOperations.FixedTimeEquals(actual, expected);
            }
            catch (FormatException)
            {
                // Повреден запис във файла с данни - приемаме го за грешна парола.
                return false;
            }
        }
    }
}
