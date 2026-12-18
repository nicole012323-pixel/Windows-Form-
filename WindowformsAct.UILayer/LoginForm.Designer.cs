namespace WindowformsAct.UILayer
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LoginForm));
            logoBox = new PictureBox();
            titleLabel = new Label();
            subtitleLabel = new Label();
            welcomeLabel = new Label();
            signinLabel = new Label();
            usernameLabel = new Label();
            userPanel = new RoundedPanel();
            userIcon = new IconBox();
            userbox = new TextBox();
            passwordLabel = new Label();
            passPanel = new RoundedPanel();
            passIcon = new IconBox();
            passbox = new TextBox();
            eyeIcon = new IconBox();
            loginbtn = new RoundedButton();
            ((System.ComponentModel.ISupportInitialize)logoBox).BeginInit();
            userPanel.SuspendLayout();
            passPanel.SuspendLayout();
            SuspendLayout();
            // 
            // logoBox
            // 
            logoBox.BackColor = Color.Transparent;
            logoBox.Image = (Image)resources.GetObject("logoBox.Image");
            logoBox.Location = new Point(110, 26);
            logoBox.Name = "logoBox";
            logoBox.Size = new Size(84, 68);
            logoBox.SizeMode = PictureBoxSizeMode.Zoom;
            logoBox.TabIndex = 8;
            logoBox.TabStop = false;
            logoBox.Click += logoBox_Click;
            // 
            // titleLabel
            // 
            titleLabel.AutoSize = true;
            titleLabel.BackColor = Color.Transparent;
            titleLabel.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point, 0);
            titleLabel.ForeColor = Color.FromArgb(40, 22, 42);
            titleLabel.Location = new Point(210, 26);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(197, 41);
            titleLabel.TabIndex = 9;
            titleLabel.Text = "PRINT SHOP";
            // 
            // subtitleLabel
            // 
            subtitleLabel.AutoSize = true;
            subtitleLabel.BackColor = Color.Transparent;
            subtitleLabel.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            subtitleLabel.ForeColor = Color.FromArgb(96, 76, 82);
            subtitleLabel.Location = new Point(210, 62);
            subtitleLabel.Name = "subtitleLabel";
            subtitleLabel.Size = new Size(148, 20);
            subtitleLabel.TabIndex = 10;
            subtitleLabel.Text = "Management System";
            // 
            // welcomeLabel
            // 
            welcomeLabel.BackColor = Color.Transparent;
            welcomeLabel.Font = new Font("Segoe UI", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            welcomeLabel.ForeColor = Color.FromArgb(40, 22, 42);
            welcomeLabel.Location = new Point(0, 120);
            welcomeLabel.Name = "welcomeLabel";
            welcomeLabel.Size = new Size(480, 44);
            welcomeLabel.TabIndex = 11;
            welcomeLabel.Text = "Welcome Back";
            welcomeLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // signinLabel
            // 
            signinLabel.BackColor = Color.Transparent;
            signinLabel.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 0);
            signinLabel.ForeColor = Color.FromArgb(96, 76, 82);
            signinLabel.Location = new Point(0, 164);
            signinLabel.Name = "signinLabel";
            signinLabel.Size = new Size(480, 26);
            signinLabel.TabIndex = 12;
            signinLabel.Text = "Sign in to your account";
            signinLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // usernameLabel
            // 
            usernameLabel.AutoSize = true;
            usernameLabel.BackColor = Color.Transparent;
            usernameLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            usernameLabel.ForeColor = Color.FromArgb(30, 18, 32);
            usernameLabel.Location = new Point(36, 208);
            usernameLabel.Name = "usernameLabel";
            usernameLabel.Size = new Size(80, 20);
            usernameLabel.TabIndex = 13;
            usernameLabel.Text = "Username";
            // 
            // userPanel
            // 
            userPanel.BackColor = Color.Transparent;
            userPanel.BorderColor = Color.FromArgb(225, 196, 202);
            userPanel.Controls.Add(userIcon);
            userPanel.Controls.Add(userbox);
            userPanel.FillColor = Color.FromArgb(255, 242, 242);
            userPanel.FocusBorderColor = Color.FromArgb(250, 64, 99);
            userPanel.Highlighted = false;
            userPanel.Location = new Point(36, 234);
            userPanel.Name = "userPanel";
            userPanel.Radius = 10;
            userPanel.Size = new Size(408, 46);
            userPanel.TabIndex = 0;
            // 
            // userIcon
            // 
            userIcon.BackColor = Color.Transparent;
            userIcon.IconColor = Color.FromArgb(122, 96, 104);
            userIcon.Kind = IconKind.User;
            userIcon.Location = new Point(14, 13);
            userIcon.Name = "userIcon";
            userIcon.Size = new Size(20, 20);
            userIcon.TabIndex = 1;
            userIcon.TabStop = false;
            // 
            // userbox
            // 
            userbox.BackColor = Color.FromArgb(255, 242, 242);
            userbox.BorderStyle = BorderStyle.None;
            userbox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            userbox.Location = new Point(46, 11);
            userbox.Name = "userbox";
            userbox.PlaceholderText = "Username";
            userbox.Size = new Size(346, 22);
            userbox.TabIndex = 0;
            // 
            // passwordLabel
            // 
            passwordLabel.AutoSize = true;
            passwordLabel.BackColor = Color.Transparent;
            passwordLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            passwordLabel.ForeColor = Color.FromArgb(30, 18, 32);
            passwordLabel.Location = new Point(36, 294);
            passwordLabel.Name = "passwordLabel";
            passwordLabel.Size = new Size(76, 20);
            passwordLabel.TabIndex = 14;
            passwordLabel.Text = "Password";
            // 
            // passPanel
            // 
            passPanel.BackColor = Color.Transparent;
            passPanel.BorderColor = Color.FromArgb(225, 196, 202);
            passPanel.Controls.Add(passIcon);
            passPanel.Controls.Add(passbox);
            passPanel.Controls.Add(eyeIcon);
            passPanel.FillColor = Color.FromArgb(255, 242, 242);
            passPanel.FocusBorderColor = Color.FromArgb(250, 64, 99);
            passPanel.Highlighted = false;
            passPanel.Location = new Point(36, 320);
            passPanel.Name = "passPanel";
            passPanel.Radius = 10;
            passPanel.Size = new Size(408, 46);
            passPanel.TabIndex = 1;
            // 
            // passIcon
            // 
            passIcon.BackColor = Color.Transparent;
            passIcon.IconColor = Color.FromArgb(122, 96, 104);
            passIcon.Kind = IconKind.Lock;
            passIcon.Location = new Point(14, 13);
            passIcon.Name = "passIcon";
            passIcon.Size = new Size(20, 20);
            passIcon.TabIndex = 2;
            passIcon.TabStop = false;
            // 
            // passbox
            // 
            passbox.BackColor = Color.FromArgb(255, 242, 242);
            passbox.BorderStyle = BorderStyle.None;
            passbox.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            passbox.Location = new Point(46, 11);
            passbox.Name = "passbox";
            passbox.PlaceholderText = "Password";
            passbox.Size = new Size(306, 22);
            passbox.TabIndex = 0;
            passbox.UseSystemPasswordChar = true;
            // 
            // eyeIcon
            // 
            eyeIcon.BackColor = Color.Transparent;
            eyeIcon.Cursor = Cursors.Hand;
            eyeIcon.IconColor = Color.FromArgb(122, 96, 104);
            eyeIcon.Kind = IconKind.Eye;
            eyeIcon.Location = new Point(368, 12);
            eyeIcon.Name = "eyeIcon";
            eyeIcon.Size = new Size(22, 22);
            eyeIcon.TabIndex = 1;
            eyeIcon.TabStop = false;
            eyeIcon.Click += eyeIcon_Click;
            // 
            // loginbtn
            // 
            loginbtn.BackColor = Color.FromArgb(250, 64, 99);
            loginbtn.FlatStyle = FlatStyle.Flat;
            loginbtn.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            loginbtn.ForeColor = Color.White;
            loginbtn.HoverColor = Color.FromArgb(232, 48, 84);
            loginbtn.Location = new Point(36, 390);
            loginbtn.Name = "loginbtn";
            loginbtn.NormalColor = Color.FromArgb(250, 64, 99);
            loginbtn.PressedColor = Color.FromArgb(210, 36, 70);
            loginbtn.Radius = 10;
            loginbtn.Size = new Size(408, 48);
            loginbtn.TabIndex = 2;
            loginbtn.Text = "Login";
            loginbtn.UseVisualStyleBackColor = false;
            loginbtn.Click += loginbtn_Click;
            // 
            // LoginForm
            // 
            AcceptButton = loginbtn;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = Color.FromArgb(254, 224, 228);
            ClientSize = new Size(480, 470);
            Controls.Add(loginbtn);
            Controls.Add(passPanel);
            Controls.Add(passwordLabel);
            Controls.Add(userPanel);
            Controls.Add(usernameLabel);
            Controls.Add(signinLabel);
            Controls.Add(welcomeLabel);
            Controls.Add(subtitleLabel);
            Controls.Add(titleLabel);
            Controls.Add(logoBox);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            Load += LoginForm_Load;
            ((System.ComponentModel.ISupportInitialize)logoBox).EndInit();
            userPanel.ResumeLayout(false);
            userPanel.PerformLayout();
            passPanel.ResumeLayout(false);
            passPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox logoBox;
        private Label titleLabel;
        private Label subtitleLabel;
        private Label welcomeLabel;
        private Label signinLabel;
        private Label usernameLabel;
        private RoundedPanel userPanel;
        private IconBox userIcon;
        private TextBox userbox;
        private Label passwordLabel;
        private RoundedPanel passPanel;
        private IconBox passIcon;
        private TextBox passbox;
        private IconBox eyeIcon;
        private RoundedButton loginbtn;
    }
}
