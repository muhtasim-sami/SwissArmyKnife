using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using SwissArmyKnife.Tools;

using DatabaseQueries = Database.DatabaseQueries;

namespace SwissArmyKnife
{
    public partial class ToolManagerForm : Form
    {
        private readonly string _username;
        private readonly int _userId;

        public ToolManagerForm()
        {
            InitializeComponent();
        }

        public ToolManagerForm(string username, int userId) : this()
        {
            _username = username;
            _userId   = userId;
        }

        private void ToolManagerForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = $"Welcome, {_username}";
            LoadStats();
        }

        private void LoadStats()
        {
            try
            {
                int nseCount = 0, pyCount = 0;
                try
                {
                    if (Directory.Exists(ScriptLocator.NseScriptsDir))
                        nseCount = Directory.GetFiles(ScriptLocator.NseScriptsDir, "*.nse").Length;
                    if (Directory.Exists(ScriptLocator.MitmAddonsDir))
                        pyCount = Directory.GetFiles(ScriptLocator.MitmAddonsDir, "*.py").Length;
                }
                catch { /* folder may not be accessible */ }

                lblNseCount.Text = $"NSE scripts:   {nseCount}";
                lblPyCount.Text  = $"Python addons: {pyCount}";

                int totalScans = DatabaseQueries.GetUserTotalScanCount(_userId);
                lblMyScans.Text = $"My scans: {totalScans}";
            }
            catch (Exception ex)
            {
                lblNseCount.Text = $"Stats unavailable: {ex.Message}";
            }
        }

        // ── Buttons ──────────────────────────────────────────────────────

        private void BtnScriptManager_Click(object sender, EventArgs e)
        {
            using var f = new ScriptManagerForm(_userId);
            f.ShowDialog(this);
            LoadStats();
        }

        private void BtnTestScript_Click(object sender, EventArgs e)
        {
            using var f = new ScriptManagerForm(_userId, startOnTestTab: true);
            f.ShowDialog(this);
        }

        private void BtnToolConfig_Click(object sender, EventArgs e)
        {
            using var f = new ToolConfigForm(_userId);
            f.ShowDialog(this);
        }

        private void BtnRecentScans_Click(object sender, EventArgs e)
        {
            using var f = new FullScanHistoryForm(_userId);
            f.ShowDialog(this);
        }

        private void BtnAuditLog_Click(object sender, EventArgs e)
        {
            using var f = new UserAuditLogForm(_userId);
            f.ShowDialog(this);
        }

        private void BtnRefreshStats_Click(object sender, EventArgs e) => LoadStats();

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Log out now?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            DatabaseQueries.LogAudit(_userId, "LOGOUT", "User",
                _userId.ToString(), $"ToolManager {_username} logged out");

            var login = new LoginForm();
            login.Show();
            Close();
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Exit the application?", "Exit",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            DatabaseQueries.LogAudit(_userId, "APPLICATION_EXIT", "User",
                _userId.ToString(), $"ToolManager {_username} exited");

            Close();
        }
    }
}
