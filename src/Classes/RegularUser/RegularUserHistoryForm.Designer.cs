using System.Drawing;
using System.Windows.Forms;

namespace SwissArmyKnife
{
    partial class RegularUserHistoryForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle       = new Label();
            lvRecords      = new ListView();
            lblNotes       = new Label();
            txtNotes       = new TextBox();
            btnUpdateNotes = new Button();
            btnDelete      = new Button();
            btnRefresh     = new Button();
            lblStatus      = new Label();

            SuspendLayout();

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            lblTitle.Location = new Point(12, 9);
            lblTitle.Text = "Scan History";

            lvRecords.Location = new Point(12, 45);
            lvRecords.Size = new Size(760, 320);
            lvRecords.View = View.Details;
            lvRecords.FullRowSelect = true;
            lvRecords.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lvRecords.Columns.Add("Id", 50);
            lvRecords.Columns.Add("Target", 160);
            lvRecords.Columns.Add("Ports", 90);
            lvRecords.Columns.Add("Hosts", 60);
            lvRecords.Columns.Add("Open", 60);
            lvRecords.Columns.Add("When", 140);
            lvRecords.Columns.Add("Notes", 200);
            lvRecords.SelectedIndexChanged += lvRecords_SelectedIndexChanged;

            lblNotes.AutoSize = true;
            lblNotes.Location = new Point(12, 375);
            lblNotes.Text = "Notes:";

            txtNotes.Location = new Point(70, 372);
            txtNotes.Size = new Size(500, 23);
            txtNotes.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            btnUpdateNotes.Location = new Point(580, 370);
            btnUpdateNotes.Size = new Size(100, 28);
            btnUpdateNotes.Text = "Update Notes";
            btnUpdateNotes.BackColor = Color.FromArgb(40, 80, 140);
            btnUpdateNotes.ForeColor = Color.White;
            btnUpdateNotes.FlatStyle = FlatStyle.Flat;
            btnUpdateNotes.Enabled = false;
            btnUpdateNotes.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnUpdateNotes.Click += btnUpdateNotes_Click;

            btnDelete.Location = new Point(686, 370);
            btnDelete.Size = new Size(90, 28);
            btnDelete.Text = "Delete";
            btnDelete.BackColor = Color.FromArgb(160, 40, 40);
            btnDelete.ForeColor = Color.White;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Enabled = false;
            btnDelete.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnDelete.Click += btnDelete_Click;

            btnRefresh.Location = new Point(12, 404);
            btnRefresh.Size = new Size(90, 28);
            btnRefresh.Text = "Refresh";
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            btnRefresh.Click += btnRefresh_Click;

            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(120, 411);
            lblStatus.Text = "";

            ClientSize = new Size(784, 440);
            Controls.Add(lblStatus);
            Controls.Add(btnRefresh);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdateNotes);
            Controls.Add(txtNotes);
            Controls.Add(lblNotes);
            Controls.Add(lvRecords);
            Controls.Add(lblTitle);
            Font = new Font("Segoe UI", 9);
            Text = "My History";
            StartPosition = FormStartPosition.CenterScreen;

            ResumeLayout(false);
            PerformLayout();
        }

        private Label    lblTitle;
        private ListView lvRecords;
        private Label    lblNotes;
        private TextBox  txtNotes;
        private Button   btnUpdateNotes;
        private Button   btnDelete;
        private Button   btnRefresh;
        private Label    lblStatus;
    }
}
