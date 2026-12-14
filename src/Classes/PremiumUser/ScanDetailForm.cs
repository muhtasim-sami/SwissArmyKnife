// ScanDetailForm.cs
using System;
using System.Drawing;
using System.Windows.Forms;

using DatabaseQueries = Database.DatabaseQueries;

namespace SwissArmyKnife
{
    public partial class ScanDetailForm : Form
    {
        private readonly int _userId;
        private readonly int _scanId;

        public ScanDetailForm(int userId, int scanId)
        {
            InitializeComponent();
            _userId = userId;
            _scanId = scanId;
            Text = $"Scan #{scanId} Detail";
            Load += (_, _) => LoadDetail();
        }

        private void LoadDetail()
        {
            try
            {
                var tree = DatabaseQueries.GetScanTree(_scanId, _userId);
                lvHosts.Items.Clear();

                foreach (var (host, ports) in tree)
                {
                    var hItem = new ListViewItem(host.IpAddress)
                    {
                        ForeColor = host.IsAlive ? Color.FromArgb(100, 220, 140) : Color.FromArgb(130, 130, 130),
                        Tag = host
                    };
                    hItem.SubItems.Add(host.Hostname ?? "");
                    hItem.SubItems.Add(host.IsAlive ? "UP" : "down");
                    hItem.SubItems.Add(host.OsHint ?? "");
                    hItem.SubItems.Add(ports.Count.ToString());
                    lvHosts.Items.Add(hItem);

                    foreach (var p in ports)
                    {
                        var pItem = new ListViewItem(host.IpAddress)
                            { ForeColor = Color.FromArgb(100, 180, 255) };
                        pItem.SubItems.Add(p.Port.ToString());
                        pItem.SubItems.Add(p.Protocol);
                        pItem.SubItems.Add(p.ServiceName ?? "");
                        pItem.SubItems.Add(p.Banner ?? "");
                        lvPorts.Items.Add(pItem);
                    }
                }

                lblStatus.Text = $"{tree.Count} host(s), " +
                                 $"{tree.Sum(t => t.ports.Count)} port(s)";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Load failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
