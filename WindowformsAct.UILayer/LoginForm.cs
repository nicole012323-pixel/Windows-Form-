using System.Drawing.Drawing2D;
using WindowformsAct.BusinessLayer;

namespace WindowformsAct.UILayer
{
    public partial class LoginForm : Form
    {
        private readonly LoginService loginService = new LoginService();

        public LoginForm()
        {
            InitializeComponent();
            DoubleBuffered = true;

            LoadLogo();

            // The field border turns pink while its text box has the cursor
            userbox.Enter += (s, e) => userPanel.Highlighted = true;
            userbox.Leave += (s, e) => userPanel.Highlighted = false;
            passbox.Enter += (s, e) => passPanel.Highlighted = true;
            passbox.Leave += (s, e) => passPanel.Highlighted = false;

            // Clicking anywhere on a field puts the cursor in its text box
            userPanel.Click += (s, e) => userbox.Focus();
            passPanel.Click += (s, e) => passbox.Focus();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            LayoutHeader();
        }

        // Centers the logo and the "PRINT SHOP / Management System" text as one group
        private void LayoutHeader()
        {
            int gap = logoBox.Width / 8;
            int textWidth = Math.Max(titleLabel.Width, subtitleLabel.Width);
            int groupWidth = logoBox.Width + gap + textWidth;

            logoBox.Left = (ClientSize.Width - groupWidth) / 2;

            int textLeft = logoBox.Right + gap;
            int overlap = (int)(4 * DeviceDpi / 96f);
            int textHeight = titleLabel.Height + subtitleLabel.Height - overlap;

            titleLabel.Left = textLeft;
            subtitleLabel.Left = textLeft;
            titleLabel.Top = logoBox.Top + (logoBox.Height - textHeight) / 2;
            subtitleLabel.Top = titleLabel.Bottom - overlap;
        }

        // Loads Resources/logo.png (embedded in the program) and uses it as the window icon too
        private void LoadLogo()
        {
            using (Stream? stream = typeof(LoginForm).Assembly.GetManifestResourceStream("logo.png"))
            {
                if (stream == null) return;

                using (Image source = Image.FromStream(stream))
                {
                    Bitmap logo = new Bitmap(source);
                    logoBox.Image = logo;

                    using (Bitmap square = new Bitmap(32, 32))
                    {
                        using (Graphics g = Graphics.FromImage(square))
                        {
                            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                            g.SmoothingMode = SmoothingMode.AntiAlias;

                            float scale = Math.Min(32f / logo.Width, 32f / logo.Height);
                            float width = logo.Width * scale;
                            float height = logo.Height * scale;
                            g.DrawImage(logo, (32f - width) / 2f, (32f - height) / 2f, width, height);
                        }

                        Icon = Icon.FromHandle(square.GetHicon());
                    }
                }
            }
        }

        // Soft pink gradient behind the whole form
        protected override void OnPaintBackground(PaintEventArgs e)
        {
            if (ClientRectangle.Width <= 0 || ClientRectangle.Height <= 0)
            {
                base.OnPaintBackground(e);
                return;
            }

            using (LinearGradientBrush brush = new LinearGradientBrush(
                ClientRectangle, Color.FromArgb(255, 233, 236), Color.FromArgb(252, 217, 223), 90f))
            {
                e.Graphics.FillRectangle(brush, ClientRectangle);
            }
        }

        // Eye button: show or hide the typed password
        private void eyeIcon_Click(object sender, EventArgs e)
        {
            passbox.UseSystemPasswordChar = !passbox.UseSystemPasswordChar;
            eyeIcon.Kind = passbox.UseSystemPasswordChar ? IconKind.Eye : IconKind.EyeOff;
            passbox.Focus();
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

        private void logoBox_Click(object sender, EventArgs e)
        {

        }

        private void userbox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
