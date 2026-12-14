using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using SwissArmyKnife.NetworkScanning;
using SwissArmyKnife.Tools;
using Database;

namespace SwissArmyKnife
{
    public partial class RegularUserScanForm : Form
    {
        private readonly int _userId;
        private CancellationTokenSource? _cts;
        private List<HostResult> _lastHosts = new();
        private string _lastTarget = "";
        private string _lastPorts  = "1-1000";
        private readonly NmapRunner _runner = new();

        public RegularUserScanForm(int userId)
        {
            InitializeComponent();
            _userId = userId;
            _runner.Status  += AppendOutput;
            _runner.RawLine += AppendOutput;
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

            string ports = cboPorts.SelectedIndex switch
            {
                0 => "1-100",
                1 => "1-1000",
                _ => "1-1000"
            };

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
                SetStatus($"Scanning {target} ({ports}) — safe NSE only");

                var opts = new NmapRunOptions
                {
                    Target            = target,
                    Ports             = ports,
                    Profile           = NmapProfile.Basic,  // safe NSE only
                    SkipHostDiscovery = true
                };

                var hosts = await _runner.RunAsync(opts, _cts.Token);
                _lastHosts  = hosts;
                _lastTarget = target;
                _lastPorts  = ports;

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
                    item.Tag = h;
                    lvHosts.Items.Add(item);

                    foreach (var p in h.OpenPorts)
                    {
                        var pi = new ListViewItem(h.IpAddress)
                        {
                            ForeColor = Color.FromArgb(100, 180, 255)
                        };
                        pi.SubItems.Add(p.Port.ToString());
                        pi.SubItems.Add(p.Protocol);
                        pi.SubItems.Add(p.ServiceName);
                        pi.SubItems.Add(p.Product + " " + p.ServiceVersion);
                        lvPorts.Items.Add(pi);
                    }
                }

                int up    = hosts.Count(h => h.IsAlive);
                int open  = hosts.Sum(h => h.OpenPorts.Count);
                SetStatus($"Done: {up} up / {hosts.Count} scanned, {open} open ports");
                btnSave.Enabled = hosts.Count > 0;
            }
            catch (OperationCanceledException)
            {
                SetStatus("Cancelled");
            }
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
	    {
		if (dlg.ShowDialog(this) == DialogResult.OK) notes = dlg.Value;
	    }

	    try
	    {
		string optionsJson = System.Text.Json.JsonSerializer.Serialize(new
		{
		    ports   = _lastPorts,
		    profile = "Basic"
		});

		int scanId = DatabaseQueries.ScanRecordPersister.Persist(
		    _userId, _lastTarget, "Basic", optionsJson, _lastHosts, notes);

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
