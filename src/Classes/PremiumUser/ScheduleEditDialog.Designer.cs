using System.Drawing;
using System.Windows.Forms;

namespace SwissArmyKnife
{
    partial class ScheduleEditDialog
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblName         = new Label();
            txtName         = new TextBox();
            lblTarget       = new Label();
            txtTarget       = new TextBox();
            lblPorts        = new Label();
            cboPorts        = new ComboBox();
            lblProfile      = new Label();
            cboProfile      = new ComboBox();
            lblFreq         = new Label();
            cboFrequency    = new ComboBox();
            lblNse          = new Label();
            chkNseDefault   = new CheckBox();
            chkNseDiscovery = new CheckBox();
            chkNseVuln      = new CheckBox();
            chkNseSafe      = new CheckBox();
            btnSave         = new Button();
            btnCancel       = new Button();

            SuspendLayout();

            lblName.AutoSize = true;
            lblName.Location = new Point(15, 18);
            lblName.Text = "Name:";

            txtName.Location = new Point(85, 15);
            txtName.Size = new Size(300, 23);

            lblTarget.AutoSize = true;
            lblTarget.Location = new Point(15, 50);
            lblTarget.Text = "Target:";

            txtTarget.Location = new Point(85, 47);
            txtTarget.Size = new Size(300, 23);
            txtTarget.Text = "127.0.0.1";

            lblPorts.AutoSize = true;
            lblPorts.Location = new Point(15, 82);
            lblPorts.Text = "Ports:";

            cboPorts.Location = new Point(85, 79);
            cboPorts.Size = new Size(140, 23);
            cboPorts.DropDownStyle = ComboBoxStyle.DropDownList;

            lblProfile.AutoSize = true;
            lblProfile.Location = new Point(240, 82);
            lblProfile.Text = "Profile:";

            cboProfile.Location = new Point(295, 79);
            cboProfile.Size = new Size(90, 23);
            cboProfile.DropDownStyle = ComboBoxStyle.DropDownList;

            lblFreq.AutoSize = true;
            lblFreq.Location = new Point(15, 114);
            lblFreq.Text = "Frequency:";

            cboFrequency.Location = new Point(85, 111);
            cboFrequency.Size = new Size(140, 23);
            cboFrequency.DropDownStyle = ComboBoxStyle.DropDownList;

            lblNse.AutoSize = true;
            lblNse.Location = new Point(15, 152);
            lblNse.Text = "NSE:";

            chkNseDefault.AutoSize = true;
            chkNseDefault.Location = new Point(85, 151);
            chkNseDefault.Text = "default";
            chkNseDefault.Checked = true;

            chkNseDiscovery.AutoSize = true;
            chkNseDiscovery.Location = new Point(155, 151);
            chkNseDiscovery.Text = "discovery";

            chkNseVuln.AutoSize = true;
            chkNseVuln.Location = new Point(235, 151);
            chkNseVuln.Text = "vuln";

            chkNseSafe.AutoSize = true;
            chkNseSafe.Location = new Point(290, 151);
            chkNseSafe.Text = "safe";

            btnSave.Location = new Point(85, 195);
            btnSave.Size = new Size(140, 30);
            btnSave.Text = "Save";
            btnSave.BackColor = Color.FromArgb(34, 139, 34);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Click += BtnSave_Click;

            btnCancel.Location = new Point(235, 195);
            btnCancel.Size = new Size(140, 30);
            btnCancel.Text = "Cancel";
            btnCancel.BackColor = Color.FromArgb(60, 60, 70);
            btnCancel.ForeColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Click += BtnCancel_Click;

            ClientSize = new Size(415, 245);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(chkNseSafe);
            Controls.Add(chkNseVuln);
            Controls.Add(chkNseDiscovery);
            Controls.Add(chkNseDefault);
            Controls.Add(lblNse);
            Controls.Add(cboFrequency);
            Controls.Add(lblFreq);
            Controls.Add(cboProfile);
            Controls.Add(lblProfile);
            Controls.Add(cboPorts);
            Controls.Add(lblPorts);
            Controls.Add(txtTarget);
            Controls.Add(lblTarget);
            Controls.Add(txtName);
            Controls.Add(lblName);

            Font = new Font("Segoe UI", 9);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Schedule Scan";
            MaximizeBox = false;
            MinimizeBox = false;

            ResumeLayout(false);
            PerformLayout();
        }

        private Label    lblName;
        private TextBox  txtName;
        private Label    lblTarget;
        private TextBox  txtTarget;
        private Label    lblPorts;
        private ComboBox cboPorts;
        private Label    lblProfile;
        private ComboBox cboProfile;
        private Label    lblFreq;
        private ComboBox cboFrequency;
        private Label    lblNse;
        private CheckBox chkNseDefault;
        private CheckBox chkNseDiscovery;
        private CheckBox chkNseVuln;
        private CheckBox chkNseSafe;
        private Button   btnSave;
        private Button   btnCancel;
    }
}
