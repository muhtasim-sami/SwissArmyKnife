using System.Drawing;
using System.Windows.Forms;

namespace SwissArmyKnife
{
    partial class PremiumScanForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTarget    = new Label();
            txtTarget    = new TextBox();
            lblPorts     = new Label();
            cboPorts     = new ComboBox();
            lblProfile   = new Label();
            cboProfile   = new ComboBox();
            lblNse       = new Label();
            chkNseDefault   = new CheckBox();
            chkNseDiscovery = new CheckBox();
            chkNseVuln      = new CheckBox();
            chkNseSafe      = new CheckBox();
            btnScan      = new Button();
            btnCancel    = new Button();
            btnSave      = new Button();
            btnSaveConfig= new Button();
            progressBar  = new ProgressBar();
            lblStatus    = new Label();
            tabs         = new TabControl();
            tabHosts     = new TabPage();
            tabPorts     = new TabPage();
            tabRaw       = new TabPage();
            lvHosts      = new ListView();
            lvPorts      = new ListView();
            rtbOutput    = new RichTextBox();

            SuspendLayout();

            lblTarget.AutoSize = true;  lblTarget.Location = new Point(12, 15);  lblTarget.Text = "Target:";
            txtTarget.Location = new Point(70, 12);  txtTarget.Size = new Size(220, 23);  txtTarget.Text = "127.0.0.1";

            lblPorts.AutoSize = true;  lblPorts.Location = new Point(300, 15);  lblPorts.Text = "Ports:";
            cboPorts.Location = new Point(345, 12);  cboPorts.Size = new Size(120, 23);
            cboPorts.DropDownStyle = ComboBoxStyle.DropDownList;
            cboPorts.Items.AddRange(new object[] { "1-100", "1-1000", "1-65535" });
            cboPorts.SelectedIndex = 1;

            lblProfile.AutoSize = true;  lblProfile.Location = new Point(475, 15);  lblProfile.Text = "Profile:";
            cboProfile.Location = new Point(525, 12);  cboProfile.Size = new Size(110, 23);
            cboProfile.DropDownStyle = ComboBoxStyle.DropDownList;
            cboProfile.Items.AddRange(new object[] { "Basic", "Standard", "Deep", "Full" });
            cboProfile.SelectedIndex = 1;

            lblNse.AutoSize = true;  lblNse.Location = new Point(650, 15);  lblNse.Text = "NSE:";
            chkNseDefault.AutoSize   = true;  chkNseDefault.Location   = new Point(690, 14);  chkNseDefault.Text   = "default";  chkNseDefault.Checked = true;
            chkNseDiscovery.AutoSize = true;  chkNseDiscovery.Location = new Point(760, 14);  chkNseDiscovery.Text = "discovery";
            chkNseVuln.AutoSize      = true;  chkNseVuln.Location      = new Point(840, 14);  chkNseVuln.Text      = "vuln";
            chkNseSafe.AutoSize      = true;  chkNseSafe.Location      = new Point(895, 14);  chkNseSafe.Text      = "safe";

            btnScan.Location = new Point(12, 45);  btnScan.Size = new Size(90, 28);
            btnScan.Text = "Scan";  btnScan.BackColor = Color.FromArgb(34, 139, 34);  btnScan.ForeColor = Color.White;
            btnScan.FlatStyle = FlatStyle.Flat;  btnScan.Click += btnScan_Click;

            btnCancel.Location = new Point(108, 45);  btnCancel.Size = new Size(80, 28);
            btnCancel.Text = "Cancel";  btnCancel.BackColor = Color.FromArgb(160, 40, 40);  btnCancel.ForeColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;  btnCancel.Enabled = false;  btnCancel.Click += btnCancel_Click;

            btnSave.Location = new Point(194, 45);  btnSave.Size = new Size(120, 28);
            btnSave.Text = "Save to History";  btnSave.BackColor = Color.FromArgb(40, 80, 140);  btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;  btnSave.Enabled = false;  btnSave.Click += btnSave_Click;

            btnSaveConfig.Location = new Point(320, 45);  btnSaveConfig.Size = new Size(130, 28);
            btnSaveConfig.Text = "Save as Config";  btnSaveConfig.BackColor = Color.FromArgb(60, 60, 70);  btnSaveConfig.ForeColor = Color.White;
            btnSaveConfig.FlatStyle = FlatStyle.Flat;  btnSaveConfig.Click += btnSaveConfig_Click;

            progressBar.Location = new Point(12, 80);  progressBar.Size = new Size(890, 6);
            progressBar.Style = ProgressBarStyle.Marquee;  progressBar.Visible = false;

            lblStatus.AutoSize = true;  lblStatus.Location = new Point(12, 92);  lblStatus.Text = "Ready";

            lvHosts.Dock = DockStyle.Fill;  lvHosts.View = View.Details;  lvHosts.FullRowSelect = true;
            lvHosts.Columns.Add("IP", 150);
            lvHosts.Columns.Add("Hostname", 200);
            lvHosts.Columns.Add("State", 70);
            lvHosts.Columns.Add("Open Ports", 90);
            lvHosts.Columns.Add("OS Hint", 220);
            lvHosts.SelectedIndexChanged += lvHosts_SelectedIndexChanged;
            tabHosts.Text = "Hosts";  tabHosts.Controls.Add(lvHosts);

            lvPorts.Dock = DockStyle.Fill;  lvPorts.View = View.Details;  lvPorts.FullRowSelect = true;
            lvPorts.Columns.Add("Host", 140);
            lvPorts.Columns.Add("Port", 60);
            lvPorts.Columns.Add("Proto", 60);
            lvPorts.Columns.Add("Service", 120);
            lvPorts.Columns.Add("Version", 200);
            lvPorts.Columns.Add("Banner / NSE", 400);
            tabPorts.Text = "Ports";  tabPorts.Controls.Add(lvPorts);

            rtbOutput.Dock = DockStyle.Fill;  rtbOutput.ReadOnly = true;
            rtbOutput.Font = new Font("Consolas", 9);
            rtbOutput.BackColor = Color.FromArgb(18, 18, 18);
            rtbOutput.ForeColor = Color.FromArgb(180, 220, 180);
            rtbOutput.WordWrap = false;
            tabRaw.Text = "Raw";  tabRaw.Controls.Add(rtbOutput);

            tabs.Location = new Point(12, 115);  tabs.Size = new Size(890, 480);
            tabs.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabs.TabPages.Add(tabHosts);
            tabs.TabPages.Add(tabPorts);
            tabs.TabPages.Add(tabRaw);

            ClientSize = new Size(914, 610);
            Controls.Add(tabs);
            Controls.Add(lblStatus);
            Controls.Add(progressBar);
            Controls.Add(btnSaveConfig);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Controls.Add(btnScan);
            Controls.Add(chkNseSafe);
            Controls.Add(chkNseVuln);
            Controls.Add(chkNseDiscovery);
            Controls.Add(chkNseDefault);
            Controls.Add(lblNse);
            Controls.Add(cboProfile);
            Controls.Add(lblProfile);
            Controls.Add(cboPorts);
            Controls.Add(lblPorts);
            Controls.Add(txtTarget);
            Controls.Add(lblTarget);
            Font = new Font("Segoe UI", 9);
            Text = "Premium Scan";
            StartPosition = FormStartPosition.CenterScreen;

            ResumeLayout(false);
            PerformLayout();
        }

        private Label    lblTarget;
        private TextBox  txtTarget;
        private Label    lblPorts;
        private ComboBox cboPorts;
        private Label    lblProfile;
        private ComboBox cboProfile;
        private Label    lblNse;
        private CheckBox chkNseDefault;
        private CheckBox chkNseDiscovery;
        private CheckBox chkNseVuln;
        private CheckBox chkNseSafe;
        private Button   btnScan;
        private Button   btnCancel;
        private Button   btnSave;
        private Button   btnSaveConfig;
        private ProgressBar progressBar;
        private Label    lblStatus;
        private TabControl tabs;
        private TabPage  tabHosts;
        private TabPage  tabPorts;
        private TabPage  tabRaw;
        private ListView lvHosts;
        private ListView lvPorts;
        private RichTextBox rtbOutput;
    }
}
