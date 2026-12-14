// ScanDetailForm.Designer.cs
using System.Drawing;
using System.Windows.Forms;

namespace SwissArmyKnife
{
    partial class ScanDetailForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            tabs      = new TabControl();
            tabHosts  = new TabPage();
            tabPorts  = new TabPage();
            lvHosts   = new ListView();
            lvPorts   = new ListView();
            lblStatus = new Label();
            btnClose  = new Button();

            SuspendLayout();

            lvHosts.Dock = DockStyle.Fill;
            lvHosts.View = View.Details;
            lvHosts.FullRowSelect = true;
            lvHosts.Columns.Add("IP", 150);
            lvHosts.Columns.Add("Hostname", 200);
            lvHosts.Columns.Add("State", 70);
            lvHosts.Columns.Add("OS Hint", 200);
            lvHosts.Columns.Add("Ports", 70);
            tabHosts.Text = "Hosts";
            tabHosts.Controls.Add(lvHosts);

            lvPorts.Dock = DockStyle.Fill;
            lvPorts.View = View.Details;
            lvPorts.FullRowSelect = true;
            lvPorts.Columns.Add("Host", 140);
            lvPorts.Columns.Add("Port", 60);
            lvPorts.Columns.Add("Proto", 60);
            lvPorts.Columns.Add("Service", 140);
            lvPorts.Columns.Add("Banner", 400);
            tabPorts.Text = "Ports";
            tabPorts.Controls.Add(lvPorts);

            tabs.Location = new Point(12, 12);
            tabs.Size = new Size(760, 460);
            tabs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabs.TabPages.Add(tabHosts);
            tabs.TabPages.Add(tabPorts);

            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(12, 480);
            lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;

            btnClose.Location = new Point(680, 476);
            btnClose.Size = new Size(90, 28);
            btnClose.Text = "Close";
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.Click += (_, _) => Close();

            ClientSize = new Size(784, 515);
            Controls.Add(btnClose);
            Controls.Add(lblStatus);
            Controls.Add(tabs);
            Font = new Font("Segoe UI", 9);
            StartPosition = FormStartPosition.CenterParent;

            ResumeLayout(false);
            PerformLayout();
        }

        private TabControl tabs;
        private TabPage    tabHosts;
        private TabPage    tabPorts;
        private ListView   lvHosts;
        private ListView   lvPorts;
        private Label      lblStatus;
        private Button     btnClose;
    }
}
