using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

using DatabaseQueries = Database.DatabaseQueries;

namespace SwissArmyKnife
{
    public partial class ViewerForm : Form
    {
        public ViewerForm()
        {
            InitializeComponent();
        }

        // Kept for compatibility if a role-based caller passes args —
        // the public viewer ignores them.
        public ViewerForm(string username, int userId) : this() { }

        private void ViewerForm_Load(object sender, EventArgs e)
        {
            lblWelcome.Text = "Available Reports";
            LoadReports();
        }

        private void LoadReports()
        {
            try
            {
                lvReports.Items.Clear();

                var reports = DatabaseQueries.GetAllReports();

                foreach (var r in reports)
                {
                    var item = new ListViewItem(r.Title) { Tag = r };
                    item.SubItems.Add(r.Format ?? "TXT");
                    item.SubItems.Add(r.ScanId?.ToString() ?? "—");
                    item.SubItems.Add(r.CreatedAt.ToLocalTime().ToString("yyyy-MM-dd HH:mm"));
                    lvReports.Items.Add(item);
                }

                if (reports.Count == 0)
                {
                    var empty = new ListViewItem("No reports available yet")
                        { ForeColor = Color.FromArgb(140, 140, 150) };
                    empty.SubItems.Add(""); empty.SubItems.Add(""); empty.SubItems.Add("");
                    lvReports.Items.Add(empty);
                }

                lblStatus.Text = $"{reports.Count} report(s)";
            }
            catch (Exception ex)
            {
                lblStatus.Text = "Load failed: " + ex.Message;
            }

            btnViewReport.Enabled = false;
            btnExportTxt.Enabled = false;
        }

        private void LvReports_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool has = lvReports.SelectedItems.Count > 0 &&
                       lvReports.SelectedItems[0].Tag is DatabaseQueries.ReportInfo;
            btnViewReport.Enabled = has;
            btnExportTxt.Enabled = has;
        }

        private void LvReports_DoubleClick(object sender, EventArgs e) => ViewSelected();
        private void BtnViewReport_Click(object sender, EventArgs e) => ViewSelected();

        private void ViewSelected()
        {
            if (lvReports.SelectedItems.Count == 0) return;
            if (lvReports.SelectedItems[0].Tag is not DatabaseQueries.ReportInfo rec) return;

            // userId = 0 → public mode: no ownership check
            using var f = new ReportViewerForm(rec.ReportId, 0);
            f.ShowDialog(this);
        }

        private void BtnExportTxt_Click(object sender, EventArgs e)
        {
            if (lvReports.SelectedItems.Count == 0) return;
            if (lvReports.SelectedItems[0].Tag is not DatabaseQueries.ReportInfo rec) return;

            using var dlg = new SaveFileDialog
            {
                Title = "Export report as TXT",
                Filter = "Text files (*.txt)|*.txt",
                FileName = $"{SanitizeFileName(rec.Title)}_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            string content = rec.Content
                ?? (!string.IsNullOrEmpty(rec.ContentPath) && File.Exists(rec.ContentPath)
                    ? File.ReadAllText(rec.ContentPath)
                    : "(no content available)");

            File.WriteAllText(dlg.FileName, content);
            MessageBox.Show($"Exported to:\n{dlg.FileName}", "Exported",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnRefresh_Click(object sender, EventArgs e) => LoadReports();

        private void BtnClose_Click(object sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Exit?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes) Close();
            Hide();

            HomepageForm homepageForm = new HomepageForm();
            homepageForm.ShowDialog();

            Close();
        }

        private static string SanitizeFileName(string name)
        {
            foreach (var c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');
            return name.Trim();
        }
    }
}
