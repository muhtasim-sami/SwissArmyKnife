

using Microsoft.VisualBasic.Logging;

namespace SwissArmyKnife
{
    public partial class HomepageForm : Form
    {

        public HomepageForm()
        {
            InitializeComponent();
        }


        private void BtnLogin_Click(object sender, EventArgs e)
        {
            Hide();

            LoginForm login = new LoginForm();
            login.ShowDialog();

            login.FormClosed += (s, args) => { this.Show(); };
            //Show();

        }



        private void BtnClose_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to exit?",
                "Exit", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }


        private void ViewerButton_Click(object sender, EventArgs e)
        {
            Hide();

            ViewerForm viewerForm = new ViewerForm();
            viewerForm.ShowDialog();

            viewerForm.FormClosed += (s, args) =>
            {
                this.Show();
            };
        }

        private void RegisterButton_Click(object sender, EventArgs e)
        {
            Hide();

            RegistrationForm registerForm = new RegistrationForm();
            registerForm.ShowDialog();

            registerForm.FormClosed += (s, args) =>
            {
                this.Show();
            };
        }
    }
}


