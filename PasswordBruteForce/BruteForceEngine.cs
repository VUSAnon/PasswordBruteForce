using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;

namespace PasswordBruteForce
{
    // Runs the search from length 1 upward without knowing the real length.
    // Connects the generator (produces candidates) with the validator (checks them).
    public class BruteForceEngine
    {
        private readonly char[] _charset;
        private readonly int _maxLength;

        public event EventHandler<ProgressEventArgs> ProgressChanged; // raised on a background thread

        public BruteForceEngine(char[] charset, int maxLength)
        {
            _charset = charset;
            _maxLength = maxLength;
        }

        // One thread per core minus one, so a core stays free for the UI.
        public int RecommendedThreadCount => Math.Max(1, Environment.ProcessorCount - 1);

        // ---- Multi-threaded attack ----
        public BruteForceResult RunMultiThread(string targetHash, CancellationToken externalToken)
        {
            var validator = new PasswordValidator(targetHash);
            var generator = new BruteForceGenerator(_charset);
            int threadCount = RecommendedThreadCount;

            // Linked source: this trips either when the user stops or when a thread finds the password.
            using var linkedCts = CancellationTokenSource.CreateLinkedTokenSource(externalToken);
            CancellationToken token = linkedCts.Token;

            long attempts = 0;
            string found = null;
            int currentLength = 0;
            var stopwatch = Stopwatch.StartNew();

            using var progressTimer = CreateProgressTimer(
                () => Volatile.Read(ref currentLength),
                () => Interlocked.Read(ref attempts),
                () => stopwatch.Elapsed);

            var options = new ParallelOptions
            {
                MaxDegreeOfParallelism = threadCount,
                CancellationToken = token
            };

            for (int length = 1; length <= _maxLength; length++)
            {
                if (token.IsCancellationRequested) break;

                Volatile.Write(ref currentLength, length); // make the new value visible to the progress thread
                int lengthForThisPass = length;             // local copy so the lambda doesn't capture the loop variable

                try
                {
                    // Each first character is one unit of work, so threads search separate blocks at the same time.
                    Parallel.ForEach(_charset, options, (firstChar, loopState) =>
                    {
                        foreach (string candidate in generator.GenerateWithPrefix(firstChar, lengthForThisPass))
                        {
                            if (token.IsCancellationRequested || loopState.ShouldExitCurrentIteration) return;

                            Interlocked.Increment(ref attempts); // atomic so no increments are lost between threads

                            if (validator.IsMatch(candidate))
                            {
                                Interlocked.CompareExchange(ref found, candidate, null); // store only if not set yet
                                linkedCts.Cancel(); // stops the other threads
                                loopState.Stop();
                                return;
                            }
                        }
                    });
                }
                catch (OperationCanceledException) { } // thrown when the token trips; expected here

                if (found != null) break;
            }

            stopwatch.Stop();

            return new BruteForceResult
            {
                FoundPassword = found,
                AttemptCount = Interlocked.Read(ref attempts), // atomic read of the 64-bit counter
                Elapsed = stopwatch.Elapsed,
                ThreadsUsed = threadCount
            };
        }

        // ---- Single-threaded attack (baseline for the comparison) ----
        public BruteForceResult RunSingleThread(string targetHash, CancellationToken externalToken)
        {
            var validator = new PasswordValidator(targetHash);
            var generator = new BruteForceGenerator(_charset);

            long attempts = 0;
            string found = null;
            int currentLength = 0;
            var stopwatch = Stopwatch.StartNew();

            using var progressTimer = CreateProgressTimer(
                () => Volatile.Read(ref currentLength),
                () => Interlocked.Read(ref attempts),
                () => stopwatch.Elapsed);

            for (int length = 1; length <= _maxLength && found == null; length++)
            {
                Volatile.Write(ref currentLength, length);

                foreach (string candidate in generator.Generate(length))
                {
                    if (externalToken.IsCancellationRequested) { found = null; break; }

                    Interlocked.Increment(ref attempts);

                    if (validator.IsMatch(candidate)) { found = candidate; break; }
                }
            }

            stopwatch.Stop();

            return new BruteForceResult
            {
                FoundPassword = found,
                AttemptCount = Interlocked.Read(ref attempts),
                Elapsed = stopwatch.Elapsed,
                ThreadsUsed = 1
            };
        }

        // ---- Helper ----
        // Raises ProgressChanged every 250 ms on a background timer.
        private Timer CreateProgressTimer(Func<int> lengthProvider, Func<long> attemptsProvider, Func<TimeSpan> elapsedProvider)
        {
            return new Timer(_ =>
            {
                ProgressChanged?.Invoke(this, new ProgressEventArgs
                {
                    CurrentLength = lengthProvider(),
                    TotalAttempts = attemptsProvider(),
                    Elapsed = elapsedProvider()
                });
            }, null, 250, 250);
        }
    }
}
