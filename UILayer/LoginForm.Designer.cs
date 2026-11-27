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
            Username = new Label();
            userbox = new TextBox();
            Password = new Label();
            passbox = new TextBox();
            loginbtn = new Button();
            SuspendLayout();
            // 
            // Username
            // 
            Username.AutoSize = true;
            Username.Font = new Font("Segoe UI", 10F);
            Username.Location = new Point(45, 40);
            Username.Name = "Username";
            Username.Size = new Size(99, 28);
            Username.TabIndex = 0;
            Username.Text = "Username";
            // 
            // userbox
            // 
            userbox.BackColor = Color.MistyRose;
            userbox.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            userbox.Location = new Point(45, 71);
            userbox.Name = "userbox";
            userbox.Size = new Size(430, 45);
            userbox.TabIndex = 1;
            // 
            // Password
            // 
            Password.AutoSize = true;
            Password.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Password.Location = new Point(45, 140);
            Password.Name = "Password";
            Password.Size = new Size(93, 28);
            Password.TabIndex = 2;
            Password.Text = "Password";
            // 
            // passbox
            // 
            passbox.BackColor = Color.MistyRose;
            passbox.Font = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point, 0);
            passbox.Location = new Point(45, 171);
            passbox.Name = "passbox";
            passbox.Size = new Size(430, 45);
            passbox.TabIndex = 3;
            passbox.UseSystemPasswordChar = true;
            // 
            // loginbtn
            // 
            loginbtn.BackColor = Color.FromArgb(255, 128, 128);
            loginbtn.Location = new Point(45, 245);
            loginbtn.Name = "loginbtn";
            loginbtn.Size = new Size(430, 57);
            loginbtn.TabIndex = 4;
            loginbtn.Text = "Login";
            loginbtn.UseVisualStyleBackColor = false;
            loginbtn.Click += loginbtn_Click;
            // 
            // LoginForm
            // 
            AcceptButton = loginbtn;
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.RosyBrown;
            ClientSize = new Size(520, 340);
            Controls.Add(loginbtn);
            Controls.Add(passbox);
            Controls.Add(Password);
            Controls.Add(userbox);
            Controls.Add(Username);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Username;
        private TextBox userbox;
        private Label Password;
        private TextBox passbox;
        private Button loginbtn;
    }
}
