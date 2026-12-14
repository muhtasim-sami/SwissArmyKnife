using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using SwissArmyKnife.NetworkScanning;
using SwissArmyKnife.Tools;

using DatabaseQueries = Database.DatabaseQueries;

namespace SwissArmyKnife
{
    public partial class PremiumScanForm : Form
    {
        private readonly int _userId;
        private CancellationTokenSource? _cts;
        private readonly NmapRunner _runner = new();
        private List<HostResult> _lastHosts = new();
        private string _lastTarget = "";
        private string _lastPorts  = "1-1000";
        private string _lastProfile = "Standard";

        public PremiumScanForm(int userId)
        {
            InitializeComponent();
            _userId = userId;
            _runner.Status  += AppendOutput;
            _runner.RawLine += AppendOutput;
        }

        // Overload for SavedConfigsForm: pre-fill controls from a config.
        public PremiumScanForm(int userId, string configName, string configJson)
            : this(userId)
        {
            Text = $"Premium Scan — {configName}";
            try
            {
                var doc = JsonDocument.Parse(configJson);
                if (doc.RootElement.TryGetProperty("target", out var t))
                    txtTarget.Text = t.GetString() ?? "";
                if (doc.RootElement.TryGetProperty("ports", out var p))
                {
                    string pv = p.GetString() ?? "1-1000";
                    int idx = cboPorts.Items.IndexOf(pv);
                    if (idx >= 0) cboPorts.SelectedIndex = idx;
                }
                if (doc.RootElement.TryGetProperty("profile", out var pr))
                {
                    string pv = pr.GetString() ?? "Standard";
                    int idx = cboProfile.Items.IndexOf(pv);
                    if (idx >= 0) cboProfile.SelectedIndex = idx;
                }
                if (doc.RootElement.TryGetProperty("nse", out var nse) && nse.ValueKind == JsonValueKind.Array)
                {
                    var set = new HashSet<string>(nse.EnumerateArray()
                        .Select(e => e.GetString()).Where(s => s != null));
                    chkNseDefault.Checked  = set.Contains("default");
                    chkNseDiscovery.Checked = set.Contains("discovery");
                    chkNseVuln.Checked     = set.Contains("vuln");
                    chkNseSafe.Checked     = set.Contains("safe");
                }
            }
            catch { /* malformed config — start blank */ }
        }

        private async void btnScan_Click(object sender, EventArgs e)
        {
            string target = txtTarget.Text.Trim();
            if (string.IsNullOrEmpty(target))
            {
                MessageBox.Show("Enter a target (IP, hostname, or CIDR).",
                    "Target required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ports = cboPorts.SelectedItem?.ToString() ?? "1-1000";
            string profileStr = cboProfile.SelectedItem?.ToString() ?? "Standard";
            NmapProfile profile = profileStr switch
            {
                "Basic"    => NmapProfile.Basic,
                "Standard" => NmapProfile.Standard,
                "Deep"     => NmapProfile.Deep,
                "Full"     => NmapProfile.Full,
                _          => NmapProfile.Standard
            };

            var nseList = new List<string>();
            if (chkNseDefault.Checked)  nseList.Add("default");
            if (chkNseDiscovery.Checked) nseList.Add("discovery");
            if (chkNseVuln.Checked)     nseList.Add("vuln");
            if (chkNseSafe.Checked)     nseList.Add("safe");
            string? nseScripts = nseList.Count > 0 ? string.Join(",", nseList) : null;

            lvHosts.Items.Clear();
            lvPorts.Items.Clear();
            rtbOutput.Clear();
            _lastHosts.Clear();
            btnSave.Enabled = false;
            btnScan.Enabled = false;
            btnCancel.Enabled = true;
            progressBar.Visible = true;
            _cts = new CancellationTokenSource();

            try
            {
                SetStatus($"Scanning {target} ({ports}) — {profileStr}");

                var opts = new NmapRunOptions
                {
                    Target            = target,
                    Ports             = ports,
                    Profile           = profile,
                    NseScripts        = nseScripts,
                    SkipHostDiscovery = true
                };

                var hosts = await _runner.RunAsync(opts, _cts.Token);
                _lastHosts   = hosts;
                _lastTarget  = target;
                _lastPorts   = ports;
                _lastProfile = profileStr;

                foreach (var h in hosts)
                {
                    var item = new ListViewItem(h.IpAddress)
                    {
                        ForeColor = h.IsAlive
                            ? Color.FromArgb(100, 220, 140)
                            : Color.FromArgb(130, 130, 130)
                    };
                    item.SubItems.Add(h.Hostname);
                    item.SubItems.Add(h.IsAlive ? "UP" : "down");
                    item.SubItems.Add(h.OpenPorts.Count.ToString());
                    item.SubItems.Add(string.IsNullOrEmpty(h.OsHint) ? "" : $"{h.OsHint} ({h.OsAccuracy}%)");
                    item.Tag = h;
                    lvHosts.Items.Add(item);

                    foreach (var p in h.OpenPorts)
                    {
                        var pi = new ListViewItem(h.IpAddress) { ForeColor = Color.FromArgb(100, 180, 255) };
                        pi.SubItems.Add(p.Port.ToString());
                        pi.SubItems.Add(p.Protocol);
                        pi.SubItems.Add(p.ServiceName);
                        pi.SubItems.Add(p.Product + " " + p.ServiceVersion);
                        pi.SubItems.Add(p.Banner);
                        lvPorts.Items.Add(pi);
                    }
                }

                int up = hosts.Count(h => h.IsAlive);
                int open = hosts.Sum(h => h.OpenPorts.Count);
                SetStatus($"Done: {up} up / {hosts.Count} scanned, {open} open ports");
                btnSave.Enabled = hosts.Count > 0;
            }
            catch (OperationCanceledException) { SetStatus("Cancelled"); }
            catch (Exception ex)
            {
                AppendOutput($"[ERROR] {ex.Message}");
                SetStatus("Error: " + ex.Message);
            }
            finally
            {
                btnScan.Enabled = true;
                btnCancel.Enabled = false;
                progressBar.Visible = false;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_lastHosts.Count == 0) return;

            string? notes = null;
            using (var dlg = new InputBoxForm("Notes for this scan (optional):", ""))
                if (dlg.ShowDialog(this) == DialogResult.OK) notes = dlg.Value;

            try
            {
                string optionsJson = JsonSerializer.Serialize(new
                {
                    ports   = _lastPorts,
                    profile = _lastProfile
                });

                int scanId = DatabaseQueries.PersistScanResult(
                    _userId, "Network", _lastTarget, _lastProfile,
                    optionsJson, _lastHosts, notes);

                MessageBox.Show($"Saved to history (scan #{scanId}).", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnSave.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Save failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnSaveConfig_Click(object sender, EventArgs e)
        {
            string target = txtTarget.Text.Trim();
            if (string.IsNullOrEmpty(target))
            {
                MessageBox.Show("Enter a target before saving a config.", "Target required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string name;
            using (var dlg = new InputBoxForm("Save configuration as:", ""))
            {
                if (dlg.ShowDialog(this) != DialogResult.OK) return;
                name = dlg.Value;
                if (string.IsNullOrWhiteSpace(name)) return;
            }

            var nseList = new List<string>();
            if (chkNseDefault.Checked)   nseList.Add("default");
            if (chkNseDiscovery.Checked) nseList.Add("discovery");
            if (chkNseVuln.Checked)      nseList.Add("vuln");
            if (chkNseSafe.Checked)      nseList.Add("safe");

            string json = JsonSerializer.Serialize(new
            {
                target  = target,
                ports   = cboPorts.SelectedItem?.ToString() ?? "1-1000",
                profile = cboProfile.SelectedItem?.ToString() ?? "Standard",
                nse     = nseList
            });

            try
            {
                int id = DatabaseQueries.SaveConfiguration(_userId, name, json);
                MessageBox.Show($"Config saved (#{id}).", "Saved",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Save config failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e) => _cts?.Cancel();

        private void lvHosts_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvHosts.SelectedItems.Count == 0) return;
            if (lvHosts.SelectedItems[0].Tag is not HostResult host) return;

            lvPorts.Items.Clear();
            foreach (var p in host.OpenPorts)
            {
                var pi = new ListViewItem(host.IpAddress);
                pi.SubItems.Add(p.Port.ToString());
                pi.SubItems.Add(p.Protocol);
                pi.SubItems.Add(p.ServiceName);
                pi.SubItems.Add(p.Product + " " + p.ServiceVersion);
                pi.SubItems.Add(p.Banner);
                lvPorts.Items.Add(pi);
            }
        }

        private void AppendOutput(string text)
        {
            if (InvokeRequired) { BeginInvoke(() => AppendOutput(text)); return; }
            rtbOutput.AppendText(text + "\n");
            rtbOutput.ScrollToCaret();
        }

        private void SetStatus(string text)
        {
            if (InvokeRequired) { BeginInvoke(() => SetStatus(text)); return; }
            lblStatus.Text = text;
        }
    }
}
