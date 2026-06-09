using System.Security.Cryptography;
using System.Text;

namespace PasswordBruteForce
{
    // One-way SHA-256 hashing with a constant salt.
    public static class PasswordHasher
    {
        private const string StaticSalt = "VU-SA-2026::BruteForce::StaticSalt";

        // Returns SHA-256(salt + password) as a 64-character lowercase hex string.
        // Stateless and static, so it is safe to call from many threads at once.
        public static string Hash(string password)
        {
            byte[] input = Encoding.UTF8.GetBytes(StaticSalt + password);
            byte[] digest = SHA256.HashData(input);

            var builder = new StringBuilder(digest.Length * 2);
            foreach (byte b in digest)
                builder.Append(b.ToString("x2")); // two hex digits per byte
            return builder.ToString();
        }
    }
}
