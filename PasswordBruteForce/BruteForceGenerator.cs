using System.Collections.Generic;

namespace PasswordBruteForce
{
    // Produces every candidate string of a given length. It does not know the target,
    // so candidate generation is kept separate from validation.
    public class BruteForceGenerator
    {
        private readonly char[] _charset;

        public BruteForceGenerator(char[] charset) => _charset = charset;

        // All candidates of the given length, produced lazily so only one exists in memory at a time.
        public IEnumerable<string> Generate(int length)
        {
            if (length <= 0) yield break;
            var buffer = new char[length];
            foreach (string candidate in Expand(buffer, 0, length))
                yield return candidate;
        }

        // Candidates of the given length with a fixed first character. Fixing the first
        // character splits the search space into separate, non-overlapping blocks, one per thread.
        public IEnumerable<string> GenerateWithPrefix(char firstChar, int length)
        {
            if (length <= 0) yield break;
            var buffer = new char[length];
            buffer[0] = firstChar;

            if (length == 1) { yield return new string(buffer); yield break; }

            foreach (string candidate in Expand(buffer, 1, length))
                yield return candidate;
        }

        // Recursively fills the buffer one position at a time and returns a copy at each full-length result.
        private IEnumerable<string> Expand(char[] buffer, int position, int length)
        {
            if (position == length) { yield return new string(buffer); yield break; }

            foreach (char c in _charset)
            {
                buffer[position] = c;
                foreach (string candidate in Expand(buffer, position + 1, length))
                    yield return candidate;
            }
        }
    }
}
