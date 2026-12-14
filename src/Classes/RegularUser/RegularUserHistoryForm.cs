using System;
using System.Drawing;
using System.Windows.Forms;

using DatabaseQueries = Database.DatabaseQueries;

namespace SwissArmyKnife
{
    public partial class RegularUserHistoryForm : Form
    {
        private readonly int _userId;

        public RegularUserHistoryForm(int userId)
        {
            InitializeComponent();
            _userId = userId;
            Load += (_, _) => LoadRecords();
        }

        private void LoadRecords()
        {
            try
            {
                var records = DatabaseQueries.GetUserScans(_userId);
                lvRecords.Items.Clear();

                foreach (var r in records)
                {
                    var item = new ListViewItem(r.ScanId.ToString()) { Tag = r };
                    item.SubItems.Add(r.Target ?? "");
                    item.SubItems.Add(r.Type ?? "");
                    item.SubItems.Add(r.Mode ?? "");
                    item.SubItems.Add(r.Status ?? "");
                    item.SubItems.Add(r.StartTime?.ToLocalTime().ToString("yyyy-MM-dd HH:mm") ?? "");
                    lvRecords.Items.Add(item);
                }

                lblStatus.Text = $"{records.Count} record(s)";

                txtNotes.Clear();
                btnUpdateNotes.Enabled = false;
                btnDelete.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Load failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lvRecords_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvRecords.SelectedItems.Count == 0) return;
            if (lvRecords.SelectedItems[0].Tag is not Database.DatabaseQueries.ScanInfo rec) return;

            // ScanInfo.Options holds the JSON we stored; Notes is not part of ScanInfo,
            // so show whatever Options carries. If you added Notes to Scans, replace
            // the line below with: txtNotes.Text = rec.Notes ?? "";
            txtNotes.Text = rec.Options ?? "";

            btnUpdateNotes.Enabled = true;
            btnDelete.Enabled = true;
        }

        private void btnRefresh_Click(object sender, EventArgs e) => LoadRecords();

        private void btnUpdateNotes_Click(object sender, EventArgs e)
        {
            if (lvRecords.SelectedItems.Count == 0) return;
            if (lvRecords.SelectedItems[0].Tag is not Database.DatabaseQueries.ScanInfo rec) return;

            try
            {
                // If you added Notes to Scans and DatabaseQueries.UpdateScanNotes:
                bool ok = DatabaseQueries.UpdateScanNotes(rec.ScanId, _userId, txtNotes.Text.Trim());

                if (ok)
                {
                    MessageBox.Show("Notes updated.", "Saved",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRecords();
                }
                else
                {
                    MessageBox.Show("Record not found or not yours.", "Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Update failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lvRecords.SelectedItems.Count == 0) return;
            if (lvRecords.SelectedItems[0].Tag is not Database.DatabaseQueries.ScanInfo rec) return;

            var confirm = MessageBox.Show(
                $"Delete scan #{rec.ScanId} for target {rec.Target}?\n\n" +
                "This also removes all host and port records for this scan.",
                "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            try
            {
                bool ok = DatabaseQueries.DeleteUserScan(rec.ScanId, _userId);
                if (ok)
                {
                    MessageBox.Show("Record deleted.", "Deleted",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRecords();
                }
                else
                {
                    MessageBox.Show("Record not found or not yours.", "Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Delete failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
