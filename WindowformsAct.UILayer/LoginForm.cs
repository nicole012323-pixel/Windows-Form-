using WindowformsAct.BusinessLayer;

namespace WindowformsAct.UILayer
{
    public partial class LoginForm : Form
    {
        private readonly LoginService loginService = new LoginService();

        public LoginForm()
        {
            InitializeComponent();
        }

        private void loginbtn_Click(object sender, EventArgs e)
        {
            string error = loginService.Validate(userbox.Text, passbox.Text);

            if (error != "")
            {
                MessageBox.Show(error);
                userbox.Focus();
                return;
            }

            this.DialogResult = DialogResult.OK;
        }
    }
}
