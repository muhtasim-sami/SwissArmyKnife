using System.Drawing;
using System.Windows.Forms;

namespace SwissArmyKnife
{
    partial class ToolConfigForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle            = new Label();
            lblSubtitle         = new Label();

            lblNmap             = new Label();
            txtNmapPath         = new TextBox();
            btnBrowseNmap       = new Button();
            lblResolvedNmap     = new Label();

            lblMitm             = new Label();
            txtMitmPath         = new TextBox();
            btnBrowseMitm       = new Button();
            lblResolvedMitm     = new Label();

            lblDefaultArgs      = new Label();
            txtDefaultArgs      = new TextBox();
            lblDefaultArgsHint  = new Label();

            lblTimeout          = new Label();
            txtScriptTimeout    = new TextBox();
            lblTimeoutHint      = new Label();

            chkShowRaw          = new CheckBox();

            btnSave             = new Button();
            btnReset            = new Button();
            lblStatus           = new Label();

            SuspendLayout();

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(117, 89, 179);
            lblTitle.Location = new Point(15, 15);
            lblTitle.Text = "Tool Configuration";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Nirmala UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(164, 165, 169);
            lblSubtitle.Location = new Point(15, 48);
            lblSubtitle.Text = "Override default tool locations and scan arguments";

            // Nmap
            lblNmap.AutoSize = true;  lblNmap.Location = new Point(15, 95);  lblNmap.Text = "Nmap path:";
            txtNmapPath.Location = new Point(150, 92);  txtNmapPath.Size = new Size(400, 23);
            txtNmapPath.PlaceholderText = "(empty = use bundled or PATH nmap)";
            btnBrowseNmap.Location = new Point(556, 90);  btnBrowseNmap.Size = new Size(70, 27);
            btnBrowseNmap.Text = "Browse";  btnBrowseNmap.FlatStyle = FlatStyle.Flat;

            lblResolvedNmap.AutoSize = true;
            lblResolvedNmap.Location = new Point(150, 118);
            lblResolvedNmap.ForeColor = Color.FromArgb(150, 150, 160);
            lblResolvedNmap.Font = new Font("Consolas", 9);
            lblResolvedNmap.Text = "Resolved: (load first)";

            // mitmdump
            lblMitm.AutoSize = true;  lblMitm.Location = new Point(15, 155);  lblMitm.Text = "Mitmdump path:";
            txtMitmPath.Location = new Point(150, 152);  txtMitmPath.Size = new Size(400, 23);
            txtMitmPath.PlaceholderText = "(empty = use bundled or PATH mitmdump)";
            btnBrowseMitm.Location = new Point(556, 150);  btnBrowseMitm.Size = new Size(70, 27);
            btnBrowseMitm.Text = "Browse";  btnBrowseMitm.FlatStyle = FlatStyle.Flat;

            lblResolvedMitm.AutoSize = true;
            lblResolvedMitm.Location = new Point(150, 178);
            lblResolvedMitm.ForeColor = Color.FromArgb(150, 150, 160);
            lblResolvedMitm.Font = new Font("Consolas", 9);
            lblResolvedMitm.Text = "Resolved: (load first)";

            // Default args
            lblDefaultArgs.AutoSize = true;  lblDefaultArgs.Location = new Point(15, 215);  lblDefaultArgs.Text = "Default nmap args:";
            txtDefaultArgs.Location = new Point(150, 212);  txtDefaultArgs.Size = new Size(400, 23);
            txtDefaultArgs.PlaceholderText = "e.g.  -T4 --max-retries 2";
            lblDefaultArgsHint.AutoSize = true;
            lblDefaultArgsHint.Location = new Point(150, 238);
            lblDefaultArgsHint.ForeColor = Color.FromArgb(150, 150, 160);
            lblDefaultArgsHint.Font = new Font("Consolas", 9);
            lblDefaultArgsHint.Text = "Appended to every nmap scan after built-in args.";

            // Timeout
            lblTimeout.AutoSize = true;  lblTimeout.Location = new Point(15, 275);  lblTimeout.Text = "Script timeout (s):";
            txtScriptTimeout.Location = new Point(150, 272);  txtScriptTimeout.Size = new Size(100, 23);
            lblTimeoutHint.AutoSize = true;
            lblTimeoutHint.Location = new Point(260, 275);
            lblTimeoutHint.ForeColor = Color.FromArgb(150, 150, 160);
            lblTimeoutHint.Font = new Font("Consolas", 9);
            lblTimeoutHint.Text = "default 120s — overrides --script-timeout";

            // Show raw
            chkShowRaw.AutoSize = true;
            chkShowRaw.Location = new Point(150, 305);
            chkShowRaw.Checked = true;
            chkShowRaw.Text = "Show raw nmap output panel during scans";
            chkShowRaw.ForeColor = Color.FromArgb(220, 220, 230);

            // Buttons
            btnSave.Location = new Point(15, 345);
            btnSave.Size = new Size(120, 32);
            btnSave.Text = "Save";
            btnSave.BackColor = Color.FromArgb(34, 140, 60);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;

            btnReset.Location = new Point(145, 345);
            btnReset.Size = new Size(140, 32);
            btnReset.Text = "Reset to defaults";
            btnReset.BackColor = Color.FromArgb(160, 40, 40);
            btnReset.ForeColor = Color.White;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.FlatAppearance.BorderSize = 0;

            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(295, 352);
            lblStatus.ForeColor = Color.FromArgb(150, 150, 160);
            lblStatus.Font = new Font("Consolas", 9);
            lblStatus.Text = "";

            ClientSize = new Size(660, 400);
            Controls.Add(lblStatus);
            Controls.Add(btnReset);
            Controls.Add(btnSave);
            Controls.Add(chkShowRaw);
            Controls.Add(lblTimeoutHint);
            Controls.Add(txtScriptTimeout);
            Controls.Add(lblTimeout);
            Controls.Add(lblDefaultArgsHint);
            Controls.Add(txtDefaultArgs);
            Controls.Add(lblDefaultArgs);
            Controls.Add(lblResolvedMitm);
            Controls.Add(btnBrowseMitm);
            Controls.Add(txtMitmPath);
            Controls.Add(lblMitm);
            Controls.Add(lblResolvedNmap);
            Controls.Add(btnBrowseNmap);
            Controls.Add(txtNmapPath);
            Controls.Add(lblNmap);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 9);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Tool Configuration";
            MaximizeBox = false;
            MinimizeBox = false;

            ResumeLayout(false);
            PerformLayout();
        }

        private Label    lblTitle;
        private Label    lblSubtitle;
        private Label    lblNmap;
        private TextBox  txtNmapPath;
        private Button   btnBrowseNmap;
        private Label    lblResolvedNmap;
        private Label    lblMitm;
        private TextBox  txtMitmPath;
        private Button   btnBrowseMitm;
        private Label    lblResolvedMitm;
        private Label    lblDefaultArgs;
        private TextBox  txtDefaultArgs;
        private Label    lblDefaultArgsHint;
        private Label    lblTimeout;
        private TextBox  txtScriptTimeout;
        private Label    lblTimeoutHint;
        private CheckBox chkShowRaw;
        private Button   btnSave;
        private Button   btnReset;
        private Label    lblStatus;
    }
}
