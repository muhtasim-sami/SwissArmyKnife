using System;
using System.Drawing;
using System.Windows.Forms;
using SwissArmyKnife.Tools;

using DatabaseQueries = Database.DatabaseQueries;

namespace SwissArmyKnife
{
    public partial class ToolConfigForm : Form
    {
        private readonly int _userId;

        public ToolConfigForm(int userId)
        {
            InitializeComponent();
            _userId = userId;
            Load += (_, _) => LoadCurrent();
            btnSave.Click  += BtnSave_Click;
            btnReset.Click += BtnReset_Click;
            btnBrowseNmap.Click += (_, _) => Browse(txtNmapPath);
            btnBrowseMitm.Click += (_, _) => Browse(txtMitmPath);
        }

        private void LoadCurrent()
        {
            try
            {
                var cfg = DatabaseQueries.GetAllToolConfigs(_userId);

                txtNmapPath.Text          = cfg.TryGetValue(DatabaseQueries.ToolConfigKeys.NmapPath, out var v1) ? v1 ?? "" : "";
                txtMitmPath.Text          = cfg.TryGetValue(DatabaseQueries.ToolConfigKeys.MitmDumpPath, out var v2) ? v2 ?? "" : "";
                txtDefaultArgs.Text       = cfg.TryGetValue(DatabaseQueries.ToolConfigKeys.DefaultNmapArgs, out var v3) ? v3 ?? "" : "";
                txtScriptTimeout.Text     = cfg.TryGetValue(DatabaseQueries.ToolConfigKeys.DefaultScriptTimeout, out var v4) ? v4 ?? "120" : "120";

                string showRaw = cfg.TryGetValue(DatabaseQueries.ToolConfigKeys.ShowRawOutput, out var v5) ? v5 ?? "true" : "true";
                chkShowRaw.Checked = showRaw.Equals("true", StringComparison.OrdinalIgnoreCase);

                // Show what the resolver currently picks for each tool
                lblResolvedNmap.Text = "Resolved: " + (ToolLocator.NmapExe ?? "(not found)");
                lblResolvedMitm.Text = "Resolved: " + (ToolLocator.MitmDumpExe ?? "(not found)");
                lblStatus.Text = "Loaded";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Load failed: " + ex.Message;
            }
        }

        private void Browse(TextBox target)
        {
            using var dlg = new OpenFileDialog
            {
                Filter = "Executables (*.exe)|*.exe|All files (*.*)|*.*",
                Title = "Select executable"
            };
            if (dlg.ShowDialog(this) == DialogResult.OK)
                target.Text = dlg.FileName;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Empty string means "clear override, use fallback"
                DatabaseQueries.SetToolConfig(_userId, DatabaseQueries.ToolConfigKeys.NmapPath,
                    string.IsNullOrWhiteSpace(txtNmapPath.Text) ? null : txtNmapPath.Text.Trim());
                DatabaseQueries.SetToolConfig(_userId, DatabaseQueries.ToolConfigKeys.MitmDumpPath,
                    string.IsNullOrWhiteSpace(txtMitmPath.Text) ? null : txtMitmPath.Text.Trim());
                DatabaseQueries.SetToolConfig(_userId, DatabaseQueries.ToolConfigKeys.DefaultNmapArgs,
                    string.IsNullOrWhiteSpace(txtDefaultArgs.Text) ? null : txtDefaultArgs.Text.Trim());
                DatabaseQueries.SetToolConfig(_userId, DatabaseQueries.ToolConfigKeys.DefaultScriptTimeout,
                    string.IsNullOrWhiteSpace(txtScriptTimeout.Text) ? null : txtScriptTimeout.Text.Trim());
                DatabaseQueries.SetToolConfig(_userId, DatabaseQueries.ToolConfigKeys.ShowRawOutput,
                    chkShowRaw.Checked ? "true" : "false");

                DatabaseQueries.LogAudit(_userId, "UPDATE_TOOL_CONFIG", "ToolConfig", null,
                    "Tool Manager updated tool configuration");

                lblResolvedNmap.Text = "Resolved: " + (ToolLocator.NmapExe ?? "(not found)");
                lblResolvedMitm.Text = "Resolved: " + (ToolLocator.MitmDumpExe ?? "(not found)");
                lblStatus.Text = "Saved at " + DateTime.Now.ToString("HH:mm:ss");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Save failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show(
                "Clear all overrides for your account? The bundled/PATH defaults will be used again.",
                "Reset to defaults", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            try
            {
                DatabaseQueries.SetToolConfig(_userId, DatabaseQueries.ToolConfigKeys.NmapPath, null);
                DatabaseQueries.SetToolConfig(_userId, DatabaseQueries.ToolConfigKeys.MitmDumpPath, null);
                DatabaseQueries.SetToolConfig(_userId, DatabaseQueries.ToolConfigKeys.DefaultNmapArgs, null);
                DatabaseQueries.SetToolConfig(_userId, DatabaseQueries.ToolConfigKeys.DefaultScriptTimeout, null);
                DatabaseQueries.SetToolConfig(_userId, DatabaseQueries.ToolConfigKeys.ShowRawOutput, null);

                LoadCurrent();
                lblStatus.Text = "Reset to defaults";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Reset failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
