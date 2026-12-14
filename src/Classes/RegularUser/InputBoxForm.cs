using System.Drawing;
using System.Windows.Forms;

namespace SwissArmyKnife
{
    public partial class InputBoxForm : Form
    {
        public string Value => txtValue.Text.Trim();

        public InputBoxForm(string prompt, string initial)
        {
            InitializeComponent();
            lblPrompt.Text = prompt;
            txtValue.Text  = initial;
        }

        private void btnOk_Click(object sender, System.EventArgs e)
        {
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, System.EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void InitializeComponent()
        {
            lblPrompt   = new Label();
            txtValue    = new TextBox();
            btnOk       = new Button();
            btnCancel   = new Button();

            lblPrompt.AutoSize = true;
            lblPrompt.Location = new Point(12, 15);

            txtValue.Location = new Point(12, 40);
            txtValue.Size = new Size(360, 23);

            btnOk.Location = new Point(210, 75);
            btnOk.Size = new Size(80, 28);
            btnOk.Text = "OK";
            btnOk.FlatStyle = FlatStyle.Flat;
            btnOk.Click += btnOk_Click;

            btnCancel.Location = new Point(296, 75);
            btnCancel.Size = new Size(80, 28);
            btnCancel.Text = "Cancel";
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.Click += btnCancel_Click;

            ClientSize = new Size(390, 115);
            Controls.Add(btnCancel);
            Controls.Add(btnOk);
            Controls.Add(txtValue);
            Controls.Add(lblPrompt);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Input";
            AcceptButton = btnOk;
            CancelButton = btnCancel;
        }

        private Label   lblPrompt;
        private TextBox txtValue;
        private Button  btnOk;
        private Button  btnCancel;
    }
}
