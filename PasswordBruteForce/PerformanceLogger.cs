using System;
using System.IO;
using System.Text;

namespace PasswordBruteForce
{
    // Builds and saves the single-thread vs multi-thread comparison.
    public class PerformanceLogger
    {
        private readonly string _logFilePath;

        public PerformanceLogger(string logFilePath = "performance_log.txt") => _logFilePath = logFilePath;

        public string LogFilePath => Path.GetFullPath(_logFilePath);

        public string BuildComparison(BruteForceResult single, BruteForceResult multi)
        {
            double singleSeconds = single.Elapsed.TotalSeconds;
            double multiSeconds = multi.Elapsed.TotalSeconds;
            double speedup = (singleSeconds > 0 && multiSeconds > 0) ? singleSeconds / multiSeconds : 0;

            var builder = new StringBuilder();
            builder.AppendLine("===== Brute-force performance comparison =====");
            builder.AppendLine($"Timestamp           : {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            builder.AppendLine($"Logical processors  : {Environment.ProcessorCount}");
            builder.AppendLine();
            builder.AppendLine("Single-thread run:");
            builder.AppendLine($"    threads : {single.ThreadsUsed}");
            builder.AppendLine($"    attempts: {single.AttemptCount:N0}");
            builder.AppendLine($"    time    : {singleSeconds:F3} s");
            builder.AppendLine($"    result  : {single.FoundPassword ?? "(not found / stopped)"}");
            builder.AppendLine();
            builder.AppendLine("Multi-thread run:");
            builder.AppendLine($"    threads : {multi.ThreadsUsed}");
            builder.AppendLine($"    attempts: {multi.AttemptCount:N0}");
            builder.AppendLine($"    time    : {multiSeconds:F3} s");
            builder.AppendLine($"    result  : {multi.FoundPassword ?? "(not found / stopped)"}");
            builder.AppendLine();
            builder.AppendLine($"Speed-up (single / multi): {speedup:F2}x");
            builder.AppendLine("==============================================");
            return builder.ToString();
        }

        public void Append(string content) => File.AppendAllText(_logFilePath, content + Environment.NewLine);
    }
}
