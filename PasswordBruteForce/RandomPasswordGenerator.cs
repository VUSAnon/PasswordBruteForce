using System;
using System.Text;

namespace PasswordBruteForce
{
    // Generates the secret password: 4 or 5 random characters from the shared alphabet.
    public class RandomPasswordGenerator
    {
        public const int MinLength = 4;
        public const int MaxLengthExclusive = 6; // upper bound is exclusive, so length is 4 or 5

        private readonly Random _random = new Random();

        public string Generate()
        {
            int length = _random.Next(MinLength, MaxLengthExclusive);
            char[] charset = Alphabet.Characters;

            var builder = new StringBuilder(length);
            for (int i = 0; i < length; i++)
                builder.Append(charset[_random.Next(charset.Length)]);
            return builder.ToString();
        }
    }
}
