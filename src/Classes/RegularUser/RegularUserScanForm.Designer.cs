using System.Drawing;
using System.Windows.Forms;

namespace SwissArmyKnife
{
    partial class RegularUserScanForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTarget   = new Label();
            txtTarget   = new TextBox();
            lblPorts    = new Label();
            cboPorts    = new ComboBox();
            btnScan     = new Button();
            btnCancel   = new Button();
            btnSave     = new Button();
            progressBar = new ProgressBar();
            lblStatus   = new Label();
            tabs        = new TabControl();
            tabHosts    = new TabPage();
            tabPorts    = new TabPage();
            tabRaw      = new TabPage();
            lvHosts     = new ListView();
            lvPorts     = new ListView();
            rtbOutput   = new RichTextBox();

            SuspendLayout();

            lblTarget.AutoSize = true;
            lblTarget.Location = new Point(12, 15);
            lblTarget.Text = "Target:";

            txtTarget.Location = new Point(70, 12);
            txtTarget.Size = new Size(260, 23);
            txtTarget.Text = "127.0.0.1";

            lblPorts.AutoSize = true;
            lblPorts.Location = new Point(340, 15);
            lblPorts.Text = "Ports:";

            cboPorts.Location = new Point(390, 12);
            cboPorts.Size = new Size(130, 23);
            cboPorts.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPorts.Items.AddRange(new object[] { "Top 100", "Top 1000" });
            cboPorts.SelectedIndex = 0;

            btnScan.Location = new Point(530, 10);
            btnScan.Size = new Size(90, 28);
            btnScan.Text = "Scan";
            btnScan.BackColor = Color.FromArgb(34, 139, 34);
            btnScan.ForeColor = Color.White;
            btnScan.FlatStyle = FlatStyle.Flat;
            btnScan.Click += btnScan_Click;

            btnCancel.Location = new Point(626, 10);
            btnCancel.Size = new Size(80, 28);
            btnCancel.Text = "Cancel";
            btnCancel.BackColor = Color.FromArgb(160, 40, 40);
            btnCancel.ForeColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Enabled = false;
            btnCancel.Click += btnCancel_Click;

            btnSave.Location = new Point(712, 10);
            btnSave.Size = new Size(100, 28);
            btnSave.Text = "Save to History";
            btnSave.BackColor = Color.FromArgb(40, 80, 140);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Enabled = false;
            btnSave.Click += btnSave_Click;

            progressBar.Location = new Point(12, 45);
            progressBar.Size = new Size(800, 6);
            progressBar.Style = ProgressBarStyle.Marquee;
            progressBar.Visible = false;

            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(12, 55);
            lblStatus.Text = "Ready";

            lvHosts.Dock = DockStyle.Fill;
            lvHosts.View = View.Details;
            lvHosts.FullRowSelect = true;
            lvHosts.Columns.Add("IP", 150);
            lvHosts.Columns.Add("Hostname", 200);
            lvHosts.Columns.Add("State", 70);
            lvHosts.Columns.Add("Open Ports", 90);
            lvHosts.SelectedIndexChanged += lvHosts_SelectedIndexChanged;
            tabHosts.Text = "Hosts";
            tabHosts.Controls.Add(lvHosts);

            lvPorts.Dock = DockStyle.Fill;
            lvPorts.View = View.Details;
            lvPorts.FullRowSelect = true;
            lvPorts.Columns.Add("Host", 140);
            lvPorts.Columns.Add("Port", 60);
            lvPorts.Columns.Add("Proto", 60);
            lvPorts.Columns.Add("Service", 120);
            lvPorts.Columns.Add("Version", 200);
            tabPorts.Text = "Ports";
            tabPorts.Controls.Add(lvPorts);

            rtbOutput.Dock = DockStyle.Fill;
            rtbOutput.ReadOnly = true;
            rtbOutput.Font = new Font("Consolas", 9);
            rtbOutput.BackColor = Color.FromArgb(18, 18, 18);
            rtbOutput.ForeColor = Color.FromArgb(180, 220, 180);
            rtbOutput.WordWrap = false;
            tabRaw.Text = "Raw";
            tabRaw.Controls.Add(rtbOutput);

            tabs.Location = new Point(12, 85);
            tabs.Size = new Size(800, 460);
            tabs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabs.TabPages.Add(tabHosts);
            tabs.TabPages.Add(tabPorts);
            tabs.TabPages.Add(tabRaw);

            ClientSize = new Size(824, 560);
            Controls.Add(tabs);
            Controls.Add(lblStatus);
            Controls.Add(progressBar);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Controls.Add(btnScan);
            Controls.Add(cboPorts);
            Controls.Add(lblPorts);
            Controls.Add(txtTarget);
            Controls.Add(lblTarget);
            Font = new Font("Segoe UI", 9);
            Text = "My Scan";
            StartPosition = FormStartPosition.CenterScreen;

            ResumeLayout(false);
            PerformLayout();
        }

        private Label          lblTarget;
        private TextBox        txtTarget;
        private Label          lblPorts;
        private ComboBox       cboPorts;
        private Button         btnScan;
        private Button         btnCancel;
        private Button         btnSave;
        private ProgressBar    progressBar;
        private Label          lblStatus;
        private TabControl     tabs;
        private TabPage        tabHosts;
        private TabPage        tabPorts;
        private TabPage        tabRaw;
        private ListView       lvHosts;
        private ListView       lvPorts;
        private RichTextBox    rtbOutput;
    }
}
