using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

using DatabaseQueries = Database.DatabaseQueries;

namespace SwissArmyKnife
{
    public partial class ReportViewerForm : Form
    {
        private readonly int _userId;
        private readonly int _reportId;
        private readonly bool _fromDb;

        // Ad-hoc display (no DB backing)
        public ReportViewerForm(string title, string content)
        {
            InitializeComponent();
            _fromDb = false;
            Text = title;
            lblTitle.Text = title;
            rtbContent.Text = content;
        }

        // DB-backed display — userId == 0 means public mode (no ownership check)
        public ReportViewerForm(int reportId, int userId)
        {
            InitializeComponent();
            _reportId = reportId;
            _userId   = userId;
            _fromDb   = true;
            Load += (_, _) => LoadFromDb();
        }

        private void LoadFromDb()
        {
            try
            {
                var rec = _userId == 0
                    ? DatabaseQueries.GetReportByIdPublic(_reportId)
                    : DatabaseQueries.GetReportById(_reportId, _userId);

                if (rec == null)
                {
                    MessageBox.Show("Report not found.", "Not found",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Close();
                    return;
                }

                Text = rec.Title;
                lblTitle.Text = rec.Title;
                lblMeta.Text = $"Format: {rec.Format}   Created: {rec.CreatedAt.ToLocalTime():yyyy-MM-dd HH:mm}";

                if (!string.IsNullOrEmpty(rec.Content))
                    rtbContent.Text = rec.Content;
                else if (!string.IsNullOrEmpty(rec.ContentPath) && File.Exists(rec.ContentPath))
                    rtbContent.Text = File.ReadAllText(rec.ContentPath);
                else
                    rtbContent.Text = "(report has no stored content and the referenced file is missing)";
            }
            catch (Exception ex)
            {
                rtbContent.Text = $"Failed to load report:\n{ex.Message}";
            }
        }

        private void BtnExportTxt_Click(object sender, EventArgs e)
        {
            using var dlg = new SaveFileDialog
            {
                Title = "Export report",
                Filter = "Text files (*.txt)|*.txt",
                FileName = $"{SanitizeFileName(lblTitle.Text)}_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
            };
            if (dlg.ShowDialog(this) != DialogResult.OK) return;

            File.WriteAllText(dlg.FileName, rtbContent.Text);
            MessageBox.Show($"Exported to:\n{dlg.FileName}", "Exported",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static string SanitizeFileName(string name)
        {
            foreach (var c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');
            return name.Trim();
        }
    }
}
