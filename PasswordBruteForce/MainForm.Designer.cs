// Auto-generated control layout for MainForm. The logic is in MainForm.cs.
namespace PasswordBruteForce
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox grpPassword;
        private System.Windows.Forms.Label lblPasswordCaption;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnGenerate;
        private System.Windows.Forms.Label lblHashCaption;
        private System.Windows.Forms.TextBox txtHash;

        private System.Windows.Forms.GroupBox grpAttack;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Button btnCompare;

        private System.Windows.Forms.GroupBox grpProgress;
        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblElapsedCaption;
        private System.Windows.Forms.Label lblElapsed;
        private System.Windows.Forms.Label lblStatusCaption;
        private System.Windows.Forms.Label lblStatus;

        private System.Windows.Forms.Label lblResultCaption;
        private System.Windows.Forms.TextBox txtResult;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpPassword = new System.Windows.Forms.GroupBox();
            this.lblPasswordCaption = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.btnGenerate = new System.Windows.Forms.Button();
            this.lblHashCaption = new System.Windows.Forms.Label();
            this.txtHash = new System.Windows.Forms.TextBox();
            this.grpAttack = new System.Windows.Forms.GroupBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.btnStop = new System.Windows.Forms.Button();
            this.btnCompare = new System.Windows.Forms.Button();
            this.grpProgress = new System.Windows.Forms.GroupBox();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblElapsedCaption = new System.Windows.Forms.Label();
            this.lblElapsed = new System.Windows.Forms.Label();
            this.lblStatusCaption = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblResultCaption = new System.Windows.Forms.Label();
            this.txtResult = new System.Windows.Forms.TextBox();
            this.grpPassword.SuspendLayout();
            this.grpAttack.SuspendLayout();
            this.grpProgress.SuspendLayout();
            this.SuspendLayout();
            //
            // grpPassword
            //
            this.grpPassword.Controls.Add(this.lblPasswordCaption);
            this.grpPassword.Controls.Add(this.txtPassword);
            this.grpPassword.Controls.Add(this.btnGenerate);
            this.grpPassword.Controls.Add(this.lblHashCaption);
            this.grpPassword.Controls.Add(this.txtHash);
            this.grpPassword.Location = new System.Drawing.Point(12, 12);
            this.grpPassword.Name = "grpPassword";
            this.grpPassword.Size = new System.Drawing.Size(536, 130);
            this.grpPassword.TabIndex = 0;
            this.grpPassword.TabStop = false;
            this.grpPassword.Text = "Password creation";
            //
            // lblPasswordCaption
            //
            this.lblPasswordCaption.AutoSize = true;
            this.lblPasswordCaption.Location = new System.Drawing.Point(15, 30);
            this.lblPasswordCaption.Name = "lblPasswordCaption";
            this.lblPasswordCaption.Size = new System.Drawing.Size(110, 15);
            this.lblPasswordCaption.TabIndex = 0;
            this.lblPasswordCaption.Text = "Generated password:";
            //
            // txtPassword
            //
            this.txtPassword.Location = new System.Drawing.Point(140, 27);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.ReadOnly = true;
            this.txtPassword.Size = new System.Drawing.Size(240, 23);
            this.txtPassword.TabIndex = 1;
            //
            // btnGenerate
            //
            this.btnGenerate.Location = new System.Drawing.Point(396, 26);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(124, 26);
            this.btnGenerate.TabIndex = 2;
            this.btnGenerate.Text = "Generate password";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.btnGenerate_Click);
            //
            // lblHashCaption
            //
            this.lblHashCaption.AutoSize = true;
            this.lblHashCaption.Location = new System.Drawing.Point(15, 68);
            this.lblHashCaption.Name = "lblHashCaption";
            this.lblHashCaption.Size = new System.Drawing.Size(110, 15);
            this.lblHashCaption.TabIndex = 3;
            this.lblHashCaption.Text = "Target SHA-256 hash:";
            //
            // txtHash
            //
            this.txtHash.Location = new System.Drawing.Point(15, 86);
            this.txtHash.Multiline = true;
            this.txtHash.Name = "txtHash";
            this.txtHash.ReadOnly = true;
            this.txtHash.Size = new System.Drawing.Size(505, 30);
            this.txtHash.TabIndex = 4;
            //
            // grpAttack
            //
            this.grpAttack.Controls.Add(this.btnStart);
            this.grpAttack.Controls.Add(this.btnStop);
            this.grpAttack.Controls.Add(this.btnCompare);
            this.grpAttack.Location = new System.Drawing.Point(12, 150);
            this.grpAttack.Name = "grpAttack";
            this.grpAttack.Size = new System.Drawing.Size(536, 70);
            this.grpAttack.TabIndex = 1;
            this.grpAttack.TabStop = false;
            this.grpAttack.Text = "Brute-force attack";
            //
            // btnStart
            //
            this.btnStart.Location = new System.Drawing.Point(15, 25);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(150, 30);
            this.btnStart.TabIndex = 0;
            this.btnStart.Text = "Start attack (multi-thread)";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            //
            // btnStop
            //
            this.btnStop.Enabled = false;
            this.btnStop.Location = new System.Drawing.Point(180, 25);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(120, 30);
            this.btnStop.TabIndex = 1;
            this.btnStop.Text = "Stop";
            this.btnStop.UseVisualStyleBackColor = true;
            this.btnStop.Click += new System.EventHandler(this.btnStop_Click);
            //
            // btnCompare
            //
            this.btnCompare.Location = new System.Drawing.Point(315, 25);
            this.btnCompare.Name = "btnCompare";
            this.btnCompare.Size = new System.Drawing.Size(205, 30);
            this.btnCompare.TabIndex = 2;
            this.btnCompare.Text = "Run performance comparison";
            this.btnCompare.UseVisualStyleBackColor = true;
            this.btnCompare.Click += new System.EventHandler(this.btnCompare_Click);
            //
            // grpProgress
            //
            this.grpProgress.Controls.Add(this.progressBar);
            this.grpProgress.Controls.Add(this.lblElapsedCaption);
            this.grpProgress.Controls.Add(this.lblElapsed);
            this.grpProgress.Controls.Add(this.lblStatusCaption);
            this.grpProgress.Controls.Add(this.lblStatus);
            this.grpProgress.Location = new System.Drawing.Point(12, 228);
            this.grpProgress.Name = "grpProgress";
            this.grpProgress.Size = new System.Drawing.Size(536, 115);
            this.grpProgress.TabIndex = 2;
            this.grpProgress.TabStop = false;
            this.grpProgress.Text = "Progress";
            //
            // progressBar
            //
            this.progressBar.Location = new System.Drawing.Point(15, 30);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(505, 23);
            this.progressBar.Style = System.Windows.Forms.ProgressBarStyle.Continuous;
            this.progressBar.TabIndex = 0;
            //
            // lblElapsedCaption
            //
            this.lblElapsedCaption.AutoSize = true;
            this.lblElapsedCaption.Location = new System.Drawing.Point(15, 66);
            this.lblElapsedCaption.Name = "lblElapsedCaption";
            this.lblElapsedCaption.Size = new System.Drawing.Size(80, 15);
            this.lblElapsedCaption.TabIndex = 1;
            this.lblElapsedCaption.Text = "Elapsed time:";
            //
            // lblElapsed
            //
            this.lblElapsed.AutoSize = true;
            this.lblElapsed.Location = new System.Drawing.Point(110, 66);
            this.lblElapsed.Name = "lblElapsed";
            this.lblElapsed.Size = new System.Drawing.Size(60, 15);
            this.lblElapsed.TabIndex = 2;
            this.lblElapsed.Text = "00:00.000";
            //
            // lblStatusCaption
            //
            this.lblStatusCaption.AutoSize = true;
            this.lblStatusCaption.Location = new System.Drawing.Point(15, 90);
            this.lblStatusCaption.Name = "lblStatusCaption";
            this.lblStatusCaption.Size = new System.Drawing.Size(45, 15);
            this.lblStatusCaption.TabIndex = 3;
            this.lblStatusCaption.Text = "Status:";
            //
            // lblStatus
            //
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(110, 90);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(30, 15);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "Idle.";
            //
            // lblResultCaption
            //
            this.lblResultCaption.AutoSize = true;
            this.lblResultCaption.Location = new System.Drawing.Point(12, 352);
            this.lblResultCaption.Name = "lblResultCaption";
            this.lblResultCaption.Size = new System.Drawing.Size(95, 15);
            this.lblResultCaption.TabIndex = 3;
            this.lblResultCaption.Text = "Result output / log:";
            //
            // txtResult
            //
            this.txtResult.Location = new System.Drawing.Point(12, 372);
            this.txtResult.Multiline = true;
            this.txtResult.Name = "txtResult";
            this.txtResult.ReadOnly = true;
            this.txtResult.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtResult.Size = new System.Drawing.Size(536, 150);
            this.txtResult.TabIndex = 4;
            //
            // MainForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(560, 534);
            this.Controls.Add(this.grpPassword);
            this.Controls.Add(this.grpAttack);
            this.Controls.Add(this.grpProgress);
            this.Controls.Add(this.lblResultCaption);
            this.Controls.Add(this.txtResult);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "SHA-256 Password Brute-Force (Multi-Threaded)";
            this.grpPassword.ResumeLayout(false);
            this.grpPassword.PerformLayout();
            this.grpAttack.ResumeLayout(false);
            this.grpProgress.ResumeLayout(false);
            this.grpProgress.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
