using System.Drawing;
using System.Windows.Forms;

namespace SwissArmyKnife
{
    partial class UserAuditLogForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lvLogs    = new ListView();
            lblStatus = new Label();
            btnRefresh = new Button();

            SuspendLayout();

            lvLogs.Dock = DockStyle.Top;
            lvLogs.Height = 460;
            lvLogs.View = View.Details;
            lvLogs.FullRowSelect = true;
            lvLogs.GridLines = false;
            lvLogs.BackColor = Color.FromArgb(35, 35, 43);
            lvLogs.ForeColor = Color.FromArgb(220, 220, 230);
            lvLogs.Columns.Add("ID", 60);
            lvLogs.Columns.Add("Action", 160);
            lvLogs.Columns.Add("Target Type", 110);
            lvLogs.Columns.Add("Target ID", 100);
            lvLogs.Columns.Add("Details", 340);
            lvLogs.Columns.Add("When", 150);

            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(12, 470);
            lblStatus.ForeColor = Color.FromArgb(150, 150, 160);

            btnRefresh.Location = new Point(740, 466);
            btnRefresh.Size = new Size(100, 28);
            btnRefresh.Text = "Refresh";
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Click += BtnRefresh_Click;

            ClientSize = new Size(860, 505);
            Controls.Add(btnRefresh);
            Controls.Add(lblStatus);
            Controls.Add(lvLogs);
            Font = new Font("Segoe UI", 9);
            Text = "My Audit Log";
            StartPosition = FormStartPosition.CenterParent;

            ResumeLayout(false);
            PerformLayout();
        }

        private ListView lvLogs;
        private Label    lblStatus;
        private Button   btnRefresh;
    }
}
