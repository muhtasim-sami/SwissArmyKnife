using System.Drawing;
using System.Windows.Forms;

namespace SwissArmyKnife
{
    partial class ReportViewerForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle     = new Label();
            lblMeta      = new Label();
            rtbContent   = new RichTextBox();
            btnExportTxt = new Button();
            btnClose     = new Button();
            pnlBottom    = new Panel();

            SuspendLayout();

            lblTitle.AutoSize = false;
            lblTitle.Height = 30;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.BackColor = Color.FromArgb(26, 26, 34);
            lblTitle.ForeColor = Color.FromArgb(117, 89, 179);
            lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTitle.Padding = new Padding(10, 0, 0, 0);
            lblTitle.Text = "Report";

            lblMeta.AutoSize = false;
            lblMeta.Height = 22;
            lblMeta.Dock = DockStyle.Top;
            lblMeta.BackColor = Color.FromArgb(26, 26, 34);
            lblMeta.ForeColor = Color.FromArgb(150, 150, 160);
            lblMeta.Font = new Font("Consolas", 9);
            lblMeta.TextAlign = ContentAlignment.MiddleLeft;
            lblMeta.Padding = new Padding(10, 0, 0, 0);
            lblMeta.Text = "";

            rtbContent.Dock = DockStyle.Fill;
            rtbContent.BackColor = Color.FromArgb(18, 18, 22);
            rtbContent.ForeColor = Color.FromArgb(220, 220, 230);
            rtbContent.Font = new Font("Consolas", 10);
            rtbContent.ReadOnly = true;
            rtbContent.WordWrap = true;
            rtbContent.BorderStyle = BorderStyle.None;

            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Height = 40;
            pnlBottom.BackColor = Color.FromArgb(26, 26, 34);

            btnExportTxt.Location = new Point(10, 6);
            btnExportTxt.Size = new Size(120, 28);
            btnExportTxt.Text = "Export TXT";
            btnExportTxt.BackColor = Color.FromArgb(40, 80, 140);
            btnExportTxt.ForeColor = Color.White;
            btnExportTxt.FlatStyle = FlatStyle.Flat;
            btnExportTxt.FlatAppearance.BorderSize = 0;
            btnExportTxt.Click += BtnExportTxt_Click;

            btnClose.Location = new Point(730, 6);
            btnClose.Size = new Size(90, 28);
            btnClose.Text = "Close";
            btnClose.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnClose.BackColor = Color.FromArgb(60, 60, 70);
            btnClose.ForeColor = Color.White;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (_, _) => Close();

            pnlBottom.Controls.Add(btnExportTxt);
            pnlBottom.Controls.Add(btnClose);

            ClientSize = new Size(860, 560);
            Controls.Add(rtbContent);
            Controls.Add(lblMeta);
            Controls.Add(lblTitle);
            Controls.Add(pnlBottom);
            Font = new Font("Segoe UI", 9);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Report Viewer";

            ResumeLayout(false);
        }

        private Label       lblTitle;
        private Label       lblMeta;
        private RichTextBox rtbContent;
        private Button      btnExportTxt;
        private Button      btnClose;
        private Panel       pnlBottom;
    }
}
