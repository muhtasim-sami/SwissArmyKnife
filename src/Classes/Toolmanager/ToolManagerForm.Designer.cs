using System.Drawing;
using System.Windows.Forms;

namespace SwissArmyKnife
{
    partial class ToolManagerForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle          = new Label();
            lblSubtitle       = new Label();
            lblRoleBadge      = new Label();
            lblWelcome        = new Label();
            btnClose          = new Label();

            btnScriptManager  = new Button();
            btnTestScript     = new Button();
            btnToolConfig     = new Button();
            btnRecentScans    = new Button();
            btnAuditLog       = new Button();
            btnLogout         = new Button();

            pnlStats          = new Panel();
            lblStatsTitle     = new Label();
            lblNseCount       = new Label();
            lblPyCount        = new Label();
            lblMyScans        = new Label();
            btnRefreshStats   = new Button();

            SuspendLayout();

            // ── Header ────────────────────────────────────────────────
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(117, 89, 179);
            lblTitle.Location = new Point(12, 20);
            lblTitle.Text = "Tool Manager";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Nirmala UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(164, 165, 169);
            lblSubtitle.Location = new Point(12, 60);
            lblSubtitle.Text = "Script authoring and tool configuration";

            lblRoleBadge.AutoSize = true;
            lblRoleBadge.BackColor = Color.FromArgb(220, 170, 40);
            lblRoleBadge.Font = new Font("Nirmala UI", 9F, FontStyle.Bold);
            lblRoleBadge.ForeColor = Color.FromArgb(30, 30, 38);
            lblRoleBadge.Location = new Point(720, 25);
            lblRoleBadge.Padding = new Padding(8, 4, 8, 4);
            lblRoleBadge.Text = "TOOL MANAGER";

            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Nirmala UI", 12F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(220, 220, 230);
            lblWelcome.Location = new Point(12, 100);
            lblWelcome.Text = "Welcome";

            btnClose.AutoSize = true;
            btnClose.Cursor = Cursors.Hand;
            btnClose.Font = new Font("Nirmala UI", 14F, FontStyle.Bold);
            btnClose.ForeColor = Color.FromArgb(164, 165, 169);
            btnClose.Location = new Point(830, 12);
            btnClose.Text = "✕";
            btnClose.Click += BtnClose_Click;

            // ── Action buttons ────────────────────────────────────────
            btnScriptManager.BackColor = Color.FromArgb(34, 140, 60);
            btnScriptManager.ForeColor = Color.White;
            btnScriptManager.FlatStyle = FlatStyle.Flat;
            btnScriptManager.FlatAppearance.BorderSize = 0;
            btnScriptManager.Font = new Font("Nirmala UI", 11F, FontStyle.Bold);
            btnScriptManager.Location = new Point(12, 145);
            btnScriptManager.Size = new Size(260, 60);
            btnScriptManager.Text = "Script Manager";
            btnScriptManager.Cursor = Cursors.Hand;
            btnScriptManager.Click += BtnScriptManager_Click;

            btnTestScript.BackColor = Color.FromArgb(40, 80, 140);
            btnTestScript.ForeColor = Color.White;
            btnTestScript.FlatStyle = FlatStyle.Flat;
            btnTestScript.FlatAppearance.BorderSize = 0;
            btnTestScript.Font = new Font("Nirmala UI", 11F, FontStyle.Bold);
            btnTestScript.Location = new Point(282, 145);
            btnTestScript.Size = new Size(260, 60);
            btnTestScript.Text = "Test Script";
            btnTestScript.Cursor = Cursors.Hand;
            btnTestScript.Click += BtnTestScript_Click;

            btnToolConfig.BackColor = Color.FromArgb(60, 60, 70);
            btnToolConfig.ForeColor = Color.White;
            btnToolConfig.FlatStyle = FlatStyle.Flat;
            btnToolConfig.FlatAppearance.BorderSize = 0;
            btnToolConfig.Font = new Font("Nirmala UI", 11F, FontStyle.Bold);
            btnToolConfig.Location = new Point(552, 145);
            btnToolConfig.Size = new Size(260, 60);
            btnToolConfig.Text = "Tool Configuration";
            btnToolConfig.Cursor = Cursors.Hand;
            btnToolConfig.Click += BtnToolConfig_Click;

            btnRecentScans.BackColor = Color.FromArgb(60, 60, 70);
            btnRecentScans.ForeColor = Color.White;
            btnRecentScans.FlatStyle = FlatStyle.Flat;
            btnRecentScans.FlatAppearance.BorderSize = 0;
            btnRecentScans.Font = new Font("Nirmala UI", 10F, FontStyle.Bold);
            btnRecentScans.Location = new Point(12, 215);
            btnRecentScans.Size = new Size(260, 45);
            btnRecentScans.Text = "Recent Scans";
            btnRecentScans.Cursor = Cursors.Hand;
            btnRecentScans.Click += BtnRecentScans_Click;

            btnAuditLog.BackColor = Color.FromArgb(60, 60, 70);
            btnAuditLog.ForeColor = Color.White;
            btnAuditLog.FlatStyle = FlatStyle.Flat;
            btnAuditLog.FlatAppearance.BorderSize = 0;
            btnAuditLog.Font = new Font("Nirmala UI", 10F, FontStyle.Bold);
            btnAuditLog.Location = new Point(282, 215);
            btnAuditLog.Size = new Size(260, 45);
            btnAuditLog.Text = "My Audit Log";
            btnAuditLog.Cursor = Cursors.Hand;
            btnAuditLog.Click += BtnAuditLog_Click;

            btnLogout.BackColor = Color.FromArgb(160, 40, 40);
            btnLogout.ForeColor = Color.White;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.Font = new Font("Nirmala UI", 10F, FontStyle.Bold);
            btnLogout.Location = new Point(552, 215);
            btnLogout.Size = new Size(260, 45);
            btnLogout.Text = "LOGOUT";
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Click += BtnLogout_Click;

            // ── Stats panel ───────────────────────────────────────────
            pnlStats.BackColor = Color.FromArgb(35, 35, 43);
            pnlStats.BorderStyle = BorderStyle.FixedSingle;
            pnlStats.Location = new Point(12, 285);
            pnlStats.Size = new Size(800, 180);

            lblStatsTitle.AutoSize = true;
            lblStatsTitle.Font = new Font("Nirmala UI", 11F, FontStyle.Bold);
            lblStatsTitle.ForeColor = Color.FromArgb(117, 89, 179);
            lblStatsTitle.Location = new Point(15, 15);
            lblStatsTitle.Text = "Workspace";

            lblNseCount.AutoSize = true;
            lblNseCount.Font = new Font("Nirmala UI", 10F);
            lblNseCount.ForeColor = Color.FromArgb(80, 200, 130);
            lblNseCount.Location = new Point(25, 50);
            lblNseCount.Text = "NSE scripts:   0";

            lblPyCount.AutoSize = true;
            lblPyCount.Font = new Font("Nirmala UI", 10F);
            lblPyCount.ForeColor = Color.FromArgb(80, 200, 130);
            lblPyCount.Location = new Point(25, 80);
            lblPyCount.Text = "Python addons: 0";

            lblMyScans.AutoSize = true;
            lblMyScans.Font = new Font("Nirmala UI", 10F);
            lblMyScans.ForeColor = Color.FromArgb(80, 200, 130);
            lblMyScans.Location = new Point(25, 110);
            lblMyScans.Text = "My scans: 0";

            btnRefreshStats.BackColor = Color.FromArgb(60, 60, 70);
            btnRefreshStats.ForeColor = Color.White;
            btnRefreshStats.FlatStyle = FlatStyle.Flat;
            btnRefreshStats.FlatAppearance.BorderSize = 0;
            btnRefreshStats.Font = new Font("Nirmala UI", 9F, FontStyle.Bold);
            btnRefreshStats.Location = new Point(680, 135);
            btnRefreshStats.Size = new Size(100, 30);
            btnRefreshStats.Text = "Refresh";
            btnRefreshStats.Cursor = Cursors.Hand;
            btnRefreshStats.Click += BtnRefreshStats_Click;

            pnlStats.Controls.Add(lblStatsTitle);
            pnlStats.Controls.Add(lblNseCount);
            pnlStats.Controls.Add(lblPyCount);
            pnlStats.Controls.Add(lblMyScans);
            pnlStats.Controls.Add(btnRefreshStats);

            // ── Form ─────────────────────────────────────────────────
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 30, 38);
            ClientSize = new Size(860, 500);
            Controls.Add(pnlStats);
            Controls.Add(btnLogout);
            Controls.Add(btnAuditLog);
            Controls.Add(btnRecentScans);
            Controls.Add(btnToolConfig);
            Controls.Add(btnTestScript);
            Controls.Add(btnScriptManager);
            Controls.Add(lblWelcome);
            Controls.Add(btnClose);
            Controls.Add(lblRoleBadge);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            Font = new Font("Nirmala UI", 9.75F, FontStyle.Bold);
            FormBorderStyle = FormBorderStyle.None;
            MinimumSize = new Size(860, 500);
            Name = "ToolManagerForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Tool Manager";
            Load += ToolManagerForm_Load;

            ResumeLayout(false);
            PerformLayout();
        }

        private Label  lblTitle;
        private Label  lblSubtitle;
        private Label  lblRoleBadge;
        private Label  lblWelcome;
        private Label  btnClose;
        private Button btnScriptManager;
        private Button btnTestScript;
        private Button btnToolConfig;
        private Button btnRecentScans;
        private Button btnAuditLog;
        private Button btnLogout;
        private Panel  pnlStats;
        private Label  lblStatsTitle;
        private Label  lblNseCount;
        private Label  lblPyCount;
        private Label  lblMyScans;
        private Button btnRefreshStats;
    }
}
