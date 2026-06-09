# SHA-256 Password Brute-Force (Multi-Threaded)

A C# WinForms application that creates a SHA-256 + salted password and then recovers
it with a multi-threaded brute-force attack. The program demonstrates genuine parallel
execution (multiple threads searching the keyspace simultaneously), stops all threads
the instant the password is found, and logs the performance difference between a
single-threaded and a multi-threaded run.

## Features

- **Password creation** — generates a random password of length 4 or 5 (`[4, 6)`) and
  hashes it with SHA-256 combined with a constant static salt.
- **Brute-force attack** — generates every combination from length 1 up to a maximum of
  6, **without being told the password length in advance**.
- **Multi-threading** — uses up to `(CPU cores − 1)` worker threads via the Task
  Parallel Library; the keyspace is partitioned by leading character so threads work in
  parallel, not sequentially.
- **Immediate stop** — when one thread finds the password, a linked cancellation token
  halts every other thread at once.
- **Independent design** — the brute-force generator and the validator are separate,
  independent classes that know nothing about each other.
- **Performance logging** — records a single-thread vs multi-thread comparison
  (attempts, time, speed-up) to `performance_log.txt`.
- **GUI** — start/stop buttons, progress indicator, elapsed-time display, and result
  output.

## Architecture (one major responsibility per file)

| File | Responsibility |
|------|----------------|
| `Program.cs` | Application entry point. |
| `MainForm.cs` / `MainForm.Designer.cs` | Graphical user interface and event handling. |
| `Alphabet.cs` | The shared character set (search space). |
| `PasswordHasher.cs` | SHA-256 hashing with a constant static salt. |
| `RandomPasswordGenerator.cs` | Random password of length 4 or 5. |
| `BruteForceGenerator.cs` | **Generator** — enumerates candidate strings (independent). |
| `PasswordValidator.cs` | **Validator** — checks a candidate against the target hash (independent). |
| `BruteForceEngine.cs` | Orchestrates single- and multi-threaded search, cancellation, progress. |
| `BruteForceResult.cs` | Result and progress data structures. |
| `PerformanceLogger.cs` | Single- vs multi-thread comparison logging. |

## Requirements

- .NET 8 SDK (or Visual Studio 2022 with the *.NET desktop development* workload).
  The project targets `net8.0-windows` and uses Windows Forms, so it builds and runs on
  Windows.

## Build & run

```bash
dotnet build
dotnet run --project PasswordBruteForce
```

Or open `PasswordBruteForce.sln` / the `.csproj` in Visual Studio and press **F5**.

## How to use

1. Click **Generate password** to create and hash a random password.
2. Click **Start attack (multi-thread)** to recover it; watch the progress, elapsed
   time, and result.
3. Click **Run performance comparison** to execute a single-threaded run followed by a
   multi-threaded run and append the comparison to `performance_log.txt`.
4. **Stop** cancels a running attack and halts all threads immediately.

## Version history

The repository is committed in clearly separated stages:

| Version | Stage | Description |
|---------|-------|-------------|
| v1.0 | Project setup & hashing | Project skeleton, `Alphabet`, `PasswordHasher` (SHA-256 + static salt). |
| v2.0 | Password generation | `RandomPasswordGenerator` producing length 4–5 passwords. |
| v3.0 | Generator & validator | Independent `BruteForceGenerator` and `PasswordValidator`. |
| v4.0 | Single-thread engine | Sequential search starting from length 1. |
| v5.0 | Multi-thread engine | Parallel search with `(cores − 1)` threads and immediate cancellation. |
| v6.0 | Graphical interface | WinForms UI: create, start/stop, progress, elapsed time, result. |
| v7.0 | Performance logging | Single- vs multi-thread comparison written to a log file. |
| v8.0 | UML & documentation | UML class diagram, README, final polish. |
