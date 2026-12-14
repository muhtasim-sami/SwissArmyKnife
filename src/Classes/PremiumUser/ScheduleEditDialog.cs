using System;
using System.Drawing;
using System.Text.Json;
using System.Windows.Forms;

namespace SwissArmyKnife
{
    public partial class ScheduleEditDialog : Form
    {
        public string ScheduleName { get; private set; } = "";
        public string ScanOptionsJson { get; private set; } = "";
        public string Frequency { get; private set; } = "Daily";

        // Create mode
        public ScheduleEditDialog()
        {
            InitializeComponent();
            cboFrequency.Items.AddRange(new object[] { "Once", "Hourly", "Daily", "Weekly" });
            cboFrequency.SelectedIndex = 2;
            cboPorts.Items.AddRange(new object[] { "1-100", "1-1000", "1-65535" });
            cboPorts.SelectedIndex = 1;
            cboProfile.Items.AddRange(new object[] { "Basic", "Standard", "Deep", "Full" });
            cboProfile.SelectedIndex = 1;
        }

        // Edit mode — pre-fill from existing schedule
        public ScheduleEditDialog(string name, string frequency, string scanOptionsJson)
            : this()
        {
            txtName.Text = name;

            int freqIdx = cboFrequency.Items.IndexOf(frequency);
            if (freqIdx >= 0) cboFrequency.SelectedIndex = freqIdx;

            try
            {
                using var doc = JsonDocument.Parse(scanOptionsJson);
                var root = doc.RootElement;
                if (root.TryGetProperty("target", out var t))
                    txtTarget.Text = t.GetString() ?? "";
                if (root.TryGetProperty("ports", out var p))
                {
                    int idx = cboPorts.Items.IndexOf(p.GetString() ?? "");
                    if (idx >= 0) cboPorts.SelectedIndex = idx;
                }
                if (root.TryGetProperty("profile", out var pr))
                {
                    int idx = cboProfile.Items.IndexOf(pr.GetString() ?? "");
                    if (idx >= 0) cboProfile.SelectedIndex = idx;
                }
                if (root.TryGetProperty("nse", out var nse) && nse.ValueKind == JsonValueKind.Array)
                {
                    var set = new System.Collections.Generic.HashSet<string>();
                    foreach (var e in nse.EnumerateArray())
                    {
                        var s = e.GetString();
                        if (s != null) set.Add(s);
                    }
                    chkNseDefault.Checked   = set.Contains("default");
                    chkNseDiscovery.Checked = set.Contains("discovery");
                    chkNseVuln.Checked      = set.Contains("vuln");
                    chkNseSafe.Checked      = set.Contains("safe");
                }
            }
            catch { /* malformed; start blank */ }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Enter a name for this schedule.", "Name required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtTarget.Text))
            {
                MessageBox.Show("Enter a target.", "Target required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var nseList = new System.Collections.Generic.List<string>();
            if (chkNseDefault.Checked)   nseList.Add("default");
            if (chkNseDiscovery.Checked) nseList.Add("discovery");
            if (chkNseVuln.Checked)      nseList.Add("vuln");
            if (chkNseSafe.Checked)      nseList.Add("safe");

            ScheduleName  = txtName.Text.Trim();
            Frequency     = cboFrequency.SelectedItem?.ToString() ?? "Daily";
            ScanOptionsJson = JsonSerializer.Serialize(new
            {
                target  = txtTarget.Text.Trim(),
                ports   = cboPorts.SelectedItem?.ToString() ?? "1-1000",
                profile = cboProfile.SelectedItem?.ToString() ?? "Standard",
                nse     = nseList
            });

            DialogResult = DialogResult.OK;
            Close();
        }

        private void BtnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
