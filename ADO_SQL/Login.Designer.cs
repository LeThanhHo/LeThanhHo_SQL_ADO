namespace ADO_SQL
{
    partial class Login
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Login));
            lb_username = new Label();
            lb_pasword = new Label();
            tb_username = new TextBox();
            tb_password = new TextBox();
            bnt_Close = new Button();
            btn_login = new Button();
            pictureBox1 = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lb_username
            // 
            lb_username.AutoSize = true;
            lb_username.Location = new Point(50, 145);
            lb_username.Name = "lb_username";
            lb_username.Size = new Size(74, 20);
            lb_username.TabIndex = 8;
            lb_username.Text = "Tài khoản:";
            // 
            // lb_pasword
            // 
            lb_pasword.AutoSize = true;
            lb_pasword.Location = new Point(50, 190);
            lb_pasword.Name = "lb_pasword";
            lb_pasword.Size = new Size(73, 20);
            lb_pasword.TabIndex = 7;
            lb_pasword.Text = "Mật khẩu:";
            // 
            // tb_username
            // 
            tb_username.Location = new Point(140, 142);
            tb_username.Name = "tb_username";
            tb_username.Size = new Size(220, 27);
            tb_username.TabIndex = 2;
            tb_username.TextChanged += tb_username_TextChanged;
            // 
            // tb_password
            // 
            tb_password.Location = new Point(140, 187);
            tb_password.Name = "tb_password";
            tb_password.PasswordChar = '*';
            tb_password.Size = new Size(220, 27);
            tb_password.TabIndex = 3;
            tb_password.TextChanged += tb_password_TextChanged;
            // 
            // bnt_Close
            // 
            bnt_Close.Location = new Point(260, 240);
            bnt_Close.Name = "bnt_Close";
            bnt_Close.Size = new Size(100, 35);
            bnt_Close.TabIndex = 4;
            bnt_Close.Text = "Hủy";
            bnt_Close.Click += bnt_Close_Click;
            // 
            // btn_login
            // 
            btn_login.BackColor = Color.LightSkyBlue;
            btn_login.Location = new Point(140, 240);
            btn_login.Name = "btn_login";
            btn_login.Size = new Size(100, 35);
            btn_login.TabIndex = 5;
            btn_login.Text = "Đăng nhập";
            btn_login.UseVisualStyleBackColor = false;
            btn_login.Click += btn_login_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(140, 20);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(150, 100);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // Login
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(430, 320);
            Controls.Add(pictureBox1);
            Controls.Add(btn_login);
            Controls.Add(bnt_Close);
            Controls.Add(tb_password);
            Controls.Add(tb_username);
            Controls.Add(lb_pasword);
            Controls.Add(lb_username);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Login";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng Nhập Hệ Thống";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lb_username;
        private Label lb_pasword;
        private TextBox tb_username;
        private TextBox tb_password;
        private Button bnt_Close;
        private Button btn_login;
        private PictureBox pictureBox1;
    }
}