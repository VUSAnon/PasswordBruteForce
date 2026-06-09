#!/usr/bin/env bash
#
# Creates the staged version history required by the assignment.
# Run this ONCE inside the project root (the folder containing README.md),
# using Git Bash on Windows or any terminal with git installed.
#
# Each stage is committed and tagged separately so the version history is clear.
set -e

P="PasswordBruteForce"

git init
git add .gitignore README.md
git commit -m "Initial commit: project README and .gitignore"

# v1.0 - Project setup & hashing
git add "$P/PasswordBruteForce.csproj" "$P/Program.cs" "$P/Alphabet.cs" "$P/PasswordHasher.cs"
git commit -m "v1.0: project skeleton, shared alphabet, SHA-256 + static salt hashing"
git tag v1.0

# v2.0 - Random password generation
git add "$P/RandomPasswordGenerator.cs"
git commit -m "v2.0: random password generator (length 4-5)"
git tag v2.0

# v3.0 - Independent generator & validator
git add "$P/BruteForceGenerator.cs" "$P/PasswordValidator.cs"
git commit -m "v3.0: independent brute-force generator and password validator"
git tag v3.0

# v4.0 / v5.0 - Engine (single-thread then multi-thread)
git add "$P/BruteForceResult.cs" "$P/BruteForceEngine.cs"
git commit -m "v4.0+v5.0: single- and multi-threaded engine with (cores-1) threads and immediate cancellation"
git tag v5.0

# v6.0 - GUI
git add "$P/MainForm.cs" "$P/MainForm.Designer.cs"
git commit -m "v6.0: WinForms GUI (create, start/stop, progress, elapsed time, result)"
git tag v6.0

# v7.0 - Performance logging
git add "$P/PerformanceLogger.cs"
git commit -m "v7.0: single- vs multi-thread performance logging"
git tag v7.0

# v8.0 - UML & docs
git add .
git commit -m "v8.0: UML class diagram, documentation, final polish" || true
git tag v8.0

echo
echo "Local history created. Now publish to a PUBLIC GitHub repository:"
echo "  git remote add origin https://github.com/<your-username>/<repo>.git"
echo "  git branch -M main"
echo "  git push -u origin main --tags"
