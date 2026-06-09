namespace PasswordBruteForce
{
    // Checks whether a single candidate matches the target. Kept separate from the generator.
    public class PasswordValidator
    {
        private readonly string _targetHash;

        public PasswordValidator(string targetHash) => _targetHash = targetHash;

        // The plaintext is unknown, so candidates are compared by their hashes.
        public bool IsMatch(string candidate) => PasswordHasher.Hash(candidate) == _targetHash;
    }
}
