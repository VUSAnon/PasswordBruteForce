using System;

namespace PasswordBruteForce
{
    // Summary of a finished or cancelled run, returned to the UI.
    public class BruteForceResult
    {
        public string FoundPassword { get; set; } // null if not found or stopped
        public bool Found => FoundPassword != null;
        public long AttemptCount { get; set; }     // long, because the count can grow very large
        public TimeSpan Elapsed { get; set; }
        public int ThreadsUsed { get; set; }
    }

    // Progress information sent from the engine to the UI during a run.
    public class ProgressEventArgs : EventArgs
    {
        public int CurrentLength { get; set; }
        public long TotalAttempts { get; set; }
        public TimeSpan Elapsed { get; set; }
    }
}
