using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

using DatabaseQueries = Database.DatabaseQueries;

namespace SwissArmyKnife
{
    public partial class FullScanHistoryForm : Form
    {
        private readonly int _userId;

        public FullScanHistoryForm(int userId)
        {
            InitializeComponent();
            _userId = userId;
            Load += (_, _) => LoadHistory();
        }

        private void LoadHistory()
        {
            try
            {
                lvHistory.Items.Clear();
                string filter = cboFilter.SelectedItem?.ToString() ?? "All";
                var scans = DatabaseQueries.GetUserScans(_userId, 0);

                foreach (var scan in scans)
                {
                    if (filter != "All" && scan.Type != filter) continue;

                    if (scan.StartTime.HasValue)
                    {
                        if (scan.StartTime.Value.Date < dtpStart.Value.Date ||
                            scan.StartTime.Value.Date > dtpEnd.Value.Date)
                            continue;
                    }

                    int hostCount = DatabaseQueries.GetHostCountForScan(scan.ScanId);
                    int openCount = DatabaseQueries.GetOpenPortCountForScan(scan.ScanId);

                    string duration = "—";
                    if (scan.StartTime.HasValue && scan.EndTime.HasValue)
                    {
                        var ts = scan.EndTime.Value - scan.StartTime.Value;
                        duration = ts.TotalSeconds < 60
                            ? $"{ts.TotalSeconds:F0}s"
                            : $"{ts.TotalMinutes:F1}m";
                    }

                    var item = new ListViewItem(scan.ScanId.ToString()) { Tag = scan };
                    item.SubItems.Add(scan.Type ?? "");
                    item.SubItems.Add(scan.Target ?? "");
                    item.SubItems.Add(scan.Mode ?? "—");
                    item.SubItems.Add(scan.StartTime?.ToLocalTime().ToString("yyyy-MM-dd HH:mm") ?? "—");
                    item.SubItems.Add(duration);
                    item.SubItems.Add(hostCount.ToString());
                    item.SubItems.Add(openCount.ToString());
                    item.SubItems.Add(scan.Status ?? "");

                    if (scan.Status == "Completed")     item.ForeColor = Color.FromArgb(60, 180, 100);
                    else if (scan.Status == "Error")    item.ForeColor = Color.FromArgb(210, 70, 70);
                    else if (scan.Status == "Running")  item.ForeColor = Color.FromArgb(220, 170, 40);

                    lvHistory.Items.Add(item);
                }

                if (lvHistory.Items.Count == 0)
                {
                    var empty = new ListViewItem("No scans match the filter")
                        { ForeColor = Color.FromArgb(130, 130, 130) };
                    for (int i = 0; i < 8; i++) empty.SubItems.Add("");
                    lvHistory.Items.Add(empty);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Load failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnFilter_Click(object sender, EventArgs e) => LoadHistory();

        private void BtnExport_Click(object sender, EventArgs e)
        {
            using var dlg = new SaveFileDialog
            {
                Title = "Export Scan History",
                Filter = "CSV Files (*.csv)|*.csv",
                FileName = $"scan_history_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
            };
            if (dlg.ShowDialog() != DialogResult.OK) return;

            var sb = new System.Text.StringBuilder();
            sb.AppendLine("Scan ID,Type,Target,Mode,Date,Duration,Hosts Up,Open Ports,Status");

            foreach (ListViewItem item in lvHistory.Items)
            {
                sb.Append('"').Append(item.SubItems[0].Text).Append("\",");
                sb.Append('"').Append(item.SubItems[1].Text).Append("\",");
                sb.Append('"').Append(item.SubItems[2].Text).Append("\",");
                sb.Append('"').Append(item.SubItems[3].Text).Append("\",");
                sb.Append('"').Append(item.SubItems[4].Text).Append("\",");
                sb.Append('"').Append(item.SubItems[5].Text).Append("\",");
                sb.Append(item.SubItems[6].Text).Append(',');
                sb.Append(item.SubItems[7].Text).Append(',');
                sb.Append('"').Append(item.SubItems[8].Text).AppendLine("\"");
            }

            System.IO.File.WriteAllText(dlg.FileName, sb.ToString());
            DatabaseQueries.LogAudit(_userId, "EXPORT_HISTORY", "ScanHistory", null,
                "Exported scan history to CSV");
            MessageBox.Show($"Exported to:\n{dlg.FileName}", "Export Complete",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LvHistory_DoubleClick(object sender, EventArgs e)
        {
            if (lvHistory.SelectedItems.Count == 0) return;
            if (lvHistory.SelectedItems[0].Tag is not DatabaseQueries.ScanInfo rec) return;

            using var detail = new ScanDetailForm(_userId, rec.ScanId);
            detail.ShowDialog(this);
        }
    }
}
