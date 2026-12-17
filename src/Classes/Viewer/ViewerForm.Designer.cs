using System.Drawing;
using System.Windows.Forms;

namespace SwissArmyKnife
{
    partial class ViewerForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle      = new Label();
            lblWelcome    = new Label();
            lvReports     = new ListView();
            btnViewReport = new Button();
            btnExportTxt  = new Button();
            btnRefresh    = new Button();
            btnClose      = new Button();
            lblStatus     = new Label();

            SuspendLayout();

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(117, 89, 179);
            lblTitle.Location = new Point(15, 15);
            lblTitle.Text = "Report Viewer";

            lblWelcome.AutoSize = true;
            lblWelcome.Font = new Font("Nirmala UI", 11, FontStyle.Bold);
            lblWelcome.ForeColor = Color.FromArgb(220, 220, 230);
            lblWelcome.Location = new Point(15, 55);
            lblWelcome.Text = "Welcome";

            lvReports.Location = new Point(15, 90);
            lvReports.Size = new Size(760, 380);
            lvReports.View = View.Details;
            lvReports.FullRowSelect = true;
            lvReports.GridLines = false;
            lvReports.BackColor = Color.FromArgb(35, 35, 43);
            lvReports.ForeColor = Color.FromArgb(220, 220, 230);
            lvReports.Font = new Font("Consolas", 9);
            lvReports.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lvReports.Columns.Add("Title", 340);
            lvReports.Columns.Add("Format", 70);
            lvReports.Columns.Add("Scan", 70);
            lvReports.Columns.Add("Created", 160);
            lvReports.SelectedIndexChanged += LvReports_SelectedIndexChanged;
            lvReports.DoubleClick += LvReports_DoubleClick;

            btnViewReport.Location = new Point(15, 480);
            btnViewReport.Size = new Size(120, 32);
            btnViewReport.Text = "View";
            btnViewReport.BackColor = Color.FromArgb(34, 140, 60);
            btnViewReport.ForeColor = Color.White;
            btnViewReport.FlatStyle = FlatStyle.Flat;
            btnViewReport.Enabled = false;
            btnViewReport.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnViewReport.Click += BtnViewReport_Click;

            btnExportTxt.Location = new Point(145, 480);
            btnExportTxt.Size = new Size(120, 32);
            btnExportTxt.Text = "Export TXT";
            btnExportTxt.BackColor = Color.FromArgb(40, 80, 140);
            btnExportTxt.ForeColor = Color.White;
            btnExportTxt.FlatStyle = FlatStyle.Flat;
            btnExportTxt.Enabled = false;
            btnExportTxt.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnExportTxt.Click += BtnExportTxt_Click;

            btnRefresh.Location = new Point(275, 480);
            btnRefresh.Size = new Size(100, 32);
            btnRefresh.Text = "Refresh";
            btnRefresh.BackColor = Color.FromArgb(60, 60, 70);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRefresh.Click += BtnRefresh_Click;

            btnClose.Location = new Point(675, 480);
            btnClose.Size = new Size(100, 32);
            btnClose.Text = "Close";
            btnClose.BackColor = Color.FromArgb(160, 40, 40);
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.Click += BtnClose_Click;

            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(15, 520);
            lblStatus.ForeColor = Color.FromArgb(150, 150, 160);
            lblStatus.Font = new Font("Consolas", 9);
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            ClientSize = new Size(790, 550);
            Controls.Add(lblStatus);
            Controls.Add(btnClose);
            Controls.Add(btnRefresh);
            Controls.Add(btnExportTxt);
            Controls.Add(btnViewReport);
            Controls.Add(lvReports);
            Controls.Add(lblWelcome);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 9);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Report Viewer";
            Load += ViewerForm_Load;

            ResumeLayout(false);
            PerformLayout();
        }

        private Label    lblTitle;
        private Label    lblWelcome;
        private ListView lvReports;
        private Button   btnViewReport;
        private Button   btnExportTxt;
        private Button   btnRefresh;
        private Button   btnClose;
        private Label    lblStatus;
    }
}
