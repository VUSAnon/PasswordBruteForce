using System.Collections.Generic;

namespace PasswordBruteForce
{
    // The character set shared by the password generator and the brute-force attack,
    // so the attack searches exactly the characters a password can contain.
    public static class Alphabet
    {
        // a-z. Immutable, so it can be read from multiple threads without locking.
        public static readonly char[] Characters = Build();

        private static char[] Build()
        {
            var list = new List<char>();
            for (char c = 'a'; c <= 'z'; c++) list.Add(c);
            // Add more ranges here to enlarge the search space.
            return list.ToArray();
        }
    }
}
