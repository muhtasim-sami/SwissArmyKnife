using System;
using System.Drawing;
using System.Windows.Forms;
using SwissArmyKnife.Tools;

using DatabaseQueries = Database.DatabaseQueries;

namespace SwissArmyKnife
{
    public partial class ScheduledScansForm : Form
    {
        private readonly int _userId;

        public ScheduledScansForm(int userId)
        {
            InitializeComponent();
            _userId = userId;
            Load += (_, _) => LoadSchedules();
        }

        private void LoadSchedules()
        {
            try
            {
                lvSchedules.Items.Clear();
                var schedules = DatabaseQueries.GetUserScheduledScans(_userId);

                foreach (var s in schedules)
                {
                    var item = new ListViewItem(s.Name) { Tag = s };
                    item.SubItems.Add(s.Enabled ? "Enabled" : "Disabled");
                    item.SubItems.Add(s.CronExpression ?? "Daily");
                    item.SubItems.Add(s.NextRun?.ToLocalTime().ToString("yyyy-MM-dd HH:mm") ?? "—");
                    item.SubItems.Add(s.ScanOptions.Length > 40
                        ? s.ScanOptions.Substring(0, 40) + "…"
                        : s.ScanOptions);

                    if (!s.Enabled)
                        item.ForeColor = Color.FromArgb(130, 130, 145);

                    lvSchedules.Items.Add(item);
                }

                if (schedules.Count == 0)
                {
                    var empty = new ListViewItem("No schedules — click 'Add Schedule' to create one")
                        { ForeColor = Color.FromArgb(150, 150, 150) };
                    empty.SubItems.Add(""); empty.SubItems.Add(""); empty.SubItems.Add(""); empty.SubItems.Add("");
                    lvSchedules.Items.Add(empty);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Load failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            using var dlg = new ScheduleEditDialog();
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                var nextRun = ScheduledScanRunner.ComputeNextRun(dlg.Frequency, DateTime.UtcNow);
                int id = DatabaseQueries.AddScheduledScan(
                    _userId, dlg.ScheduleName, dlg.ScanOptionsJson, dlg.Frequency, nextRun);

                DatabaseQueries.LogAudit(
                    _userId, "ADD_SCHEDULE", "ScheduledScan", id.ToString(),
                    $"Created schedule '{dlg.ScheduleName}' ({dlg.Frequency})");

                LoadSchedules();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Add failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (lvSchedules.SelectedItems.Count == 0) return;
            if (lvSchedules.SelectedItems[0].Tag is not DatabaseQueries.ScheduledScanInfo rec) return;

            using var dlg = new ScheduleEditDialog(rec.Name, rec.CronExpression ?? "Daily", rec.ScanOptions);
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                var nextRun = ScheduledScanRunner.ComputeNextRun(dlg.Frequency, DateTime.UtcNow);
                bool ok = DatabaseQueries.EditScheduledScan(
                    rec.ScheduleId, _userId, dlg.ScheduleName, dlg.ScanOptionsJson, dlg.Frequency, nextRun);

                if (ok)
                {
                    DatabaseQueries.LogAudit(
                        _userId, "EDIT_SCHEDULE", "ScheduledScan", rec.ScheduleId.ToString(),
                        $"Edited schedule '{dlg.ScheduleName}'");
                    LoadSchedules();
                }
                else
                {
                    MessageBox.Show("Schedule not found or not yours.", "Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Edit failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (lvSchedules.SelectedItems.Count == 0) return;
            if (lvSchedules.SelectedItems[0].Tag is not DatabaseQueries.ScheduledScanInfo rec) return;

            var confirm = MessageBox.Show(
                $"Delete schedule '{rec.Name}'?", "Confirm delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirm != DialogResult.Yes) return;

            try
            {
                DatabaseQueries.DeleteScheduledScan(rec.ScheduleId, _userId);
                DatabaseQueries.LogAudit(
                    _userId, "DELETE_SCHEDULE", "ScheduledScan", rec.ScheduleId.ToString(),
                    $"Deleted schedule '{rec.Name}'");
                LoadSchedules();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Delete failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnToggle_Click(object sender, EventArgs e)
        {
            if (lvSchedules.SelectedItems.Count == 0) return;
            if (lvSchedules.SelectedItems[0].Tag is not DatabaseQueries.ScheduledScanInfo rec) return;

            try
            {
                bool newEnabled = !rec.Enabled;
                DateTime? nextRun = newEnabled
                    ? ScheduledScanRunner.ComputeNextRun(rec.CronExpression, DateTime.UtcNow)
                    : null;

                bool ok = DatabaseQueries.UpdateScheduledScan(
                    rec.ScheduleId, _userId, newEnabled, nextRun);

                if (ok)
                {
                    DatabaseQueries.LogAudit(
                        _userId, newEnabled ? "ENABLE_SCHEDULE" : "DISABLE_SCHEDULE",
                        "ScheduledScan", rec.ScheduleId.ToString(),
                        $"Schedule '{rec.Name}' {(newEnabled ? "enabled" : "disabled")}");
                    LoadSchedules();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Toggle failed:\n{ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
