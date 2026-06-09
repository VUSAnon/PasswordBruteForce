using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PasswordBruteForce
{
    // Main window. The search runs on a background thread so the window stays responsive.
    public partial class MainForm : Form
    {
        private const int MaxBruteForceLength = 6;

        private readonly RandomPasswordGenerator _passwordGenerator = new RandomPasswordGenerator();
        private readonly BruteForceEngine _engine = new BruteForceEngine(Alphabet.Characters, MaxBruteForceLength);
        private readonly PerformanceLogger _logger = new PerformanceLogger();

        // This timer ticks on the UI thread, so it can update labels directly.
        private readonly System.Windows.Forms.Timer _uiTimer = new System.Windows.Forms.Timer();
        private readonly System.Diagnostics.Stopwatch _uiStopwatch = new System.Diagnostics.Stopwatch();

        private CancellationTokenSource _cts;
        private string _targetHash;
        private string _plaintextForReference;

        public MainForm()
        {
            InitializeComponent();
            _engine.ProgressChanged += Engine_ProgressChanged;

            _uiTimer.Interval = 100;
            _uiTimer.Tick += (s, e) => lblElapsed.Text = _uiStopwatch.Elapsed.ToString(@"mm\:ss\.fff");

            // Add a small inner margin so the first character is not clipped by the textbox border.
            SetTextMargin(txtPassword, 6, 6);
            SetTextMargin(txtHash, 6, 6);

            UpdateButtons(running: false, hasPassword: false);
        }

        // Creates a password and keeps only its hash; the attack works from the hash.
        private void btnGenerate_Click(object sender, EventArgs e)
        {
            _plaintextForReference = _passwordGenerator.Generate();
            _targetHash = PasswordHasher.Hash(_plaintextForReference);

            txtPassword.Text = _plaintextForReference;
            txtHash.Text = _targetHash;

            lblStatus.Text = $"Password created (length {_plaintextForReference.Length}). Ready to attack.";
            progressBar.Value = 0;
            lblElapsed.Text = "00:00.000";
            txtResult.Clear();
            AppendResult("A new random password was generated and hashed with SHA-256 + static salt.");
            AppendResult("The brute-force engine is NOT given the password length; it starts at length 1.");

            UpdateButtons(running: false, hasPassword: true);
        }

        private async void btnStart_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_targetHash))
            {
                MessageBox.Show("Please generate a password first.", "No password",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _cts = new CancellationTokenSource();
            BeginRunUi($"Attacking with {_engine.RecommendedThreadCount} thread(s) " +
                       $"(of {Environment.ProcessorCount} logical processors)...");
            AppendResult($"Multi-threaded attack started using {_engine.RecommendedThreadCount} worker thread(s).");

            string hash = _targetHash;
            CancellationToken token = _cts.Token;

            // Run the search off the UI thread; the window keeps working while we await the result.
            BruteForceResult result = await Task.Run(() => _engine.RunMultiThread(hash, token));

            EndRunUi();

            if (result.Found)
            {
                progressBar.Value = progressBar.Maximum;
                AppendResult($"PASSWORD FOUND: \"{result.FoundPassword}\"");
                AppendResult($"Attempts: {result.AttemptCount:N0}  |  Time: {result.Elapsed.TotalSeconds:F3} s  |  Threads: {result.ThreadsUsed}");
                lblStatus.Text = $"Found \"{result.FoundPassword}\" after {result.AttemptCount:N0} attempts.";
            }
            else
            {
                AppendResult($"Attack stopped before completion. Attempts so far: {result.AttemptCount:N0}.");
                lblStatus.Text = "Stopped.";
            }
        }

        // Requests cancellation; the engine checks for it and stops on its own.
        private void btnStop_Click(object sender, EventArgs e)
        {
            _cts?.Cancel();
            lblStatus.Text = "Stopping all threads...";
            AppendResult("Stop requested - signalling all threads to halt immediately.");
        }

        // Runs the single-threaded version, then the multi-threaded one, then logs the comparison.
        private async void btnCompare_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_targetHash))
            {
                MessageBox.Show("Please generate a password first.", "No password",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _cts = new CancellationTokenSource();
            BeginRunUi("Running single-threaded baseline, then multi-threaded run...");
            AppendResult("Performance comparison started.");

            string hash = _targetHash;
            CancellationToken token = _cts.Token;

            BruteForceResult single = await Task.Run(() => _engine.RunSingleThread(hash, token));
            AppendResult($"Single-thread: {single.AttemptCount:N0} attempts in {single.Elapsed.TotalSeconds:F3} s.");

            BruteForceResult multi = await Task.Run(() => _engine.RunMultiThread(hash, token));
            AppendResult($"Multi-thread ({multi.ThreadsUsed} threads): {multi.AttemptCount:N0} attempts in {multi.Elapsed.TotalSeconds:F3} s.");

            string report = _logger.BuildComparison(single, multi);
            _logger.Append(report);

            EndRunUi();
            progressBar.Value = progressBar.Maximum;

            AppendResult("----- Comparison -----");
            AppendResult(report);
            AppendResult($"The comparison was appended to: {_logger.LogFilePath}");
            lblStatus.Text = "Comparison complete.";
        }

        // Progress arrives on a background thread, so it is marshalled back onto the UI thread before updating controls.
        private void Engine_ProgressChanged(object sender, ProgressEventArgs e)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => Engine_ProgressChanged(sender, e)));
                return;
            }

            lblStatus.Text = $"Searching length {e.CurrentLength} - {e.TotalAttempts:N0} candidates tested.";
            lblElapsed.Text = e.Elapsed.ToString(@"mm\:ss\.fff");
        }

        // ---- UI state helpers ----
        private void BeginRunUi(string status)
        {
            lblStatus.Text = status;
            progressBar.Style = ProgressBarStyle.Marquee;
            progressBar.MarqueeAnimationSpeed = 30;
            _uiStopwatch.Restart();
            _uiTimer.Start();
            SetBusy(true);
        }

        private void EndRunUi()
        {
            _uiTimer.Stop();
            _uiStopwatch.Stop();
            lblElapsed.Text = _uiStopwatch.Elapsed.ToString(@"mm\:ss\.fff");
            progressBar.Style = ProgressBarStyle.Continuous;
            SetBusy(false);
        }

        private void SetBusy(bool busy)
        {
            btnGenerate.Enabled = !busy;
            btnStart.Enabled = !busy;
            btnCompare.Enabled = !busy;
            btnStop.Enabled = busy;
        }

        private void UpdateButtons(bool running, bool hasPassword)
        {
            btnGenerate.Enabled = !running;
            btnStart.Enabled = !running && hasPassword;
            btnCompare.Enabled = !running && hasPassword;
            btnStop.Enabled = running;
        }

        private void AppendResult(string line) => txtResult.AppendText(line + Environment.NewLine);

        // Sets the left/right inner text margin of a textbox so characters are not clipped by the border.
        private const int EM_SETMARGINS = 0x00D3;
        private const int EC_LEFTMARGIN = 0x0001;
        private const int EC_RIGHTMARGIN = 0x0002;

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);

        private static void SetTextMargin(TextBox box, int left, int right)
        {
            SendMessage(box.Handle, EM_SETMARGINS,
                (IntPtr)(EC_LEFTMARGIN | EC_RIGHTMARGIN),
                (IntPtr)((right << 16) | (left & 0xFFFF)));
        }
    }
}
