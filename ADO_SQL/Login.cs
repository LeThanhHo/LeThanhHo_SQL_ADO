using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace ADO_SQL
{
    public partial class Login : Form
    {
        
        string strCon = "Data Source=MSI;Initial Catalog=QLSV;User Id=sa;Password=sa;TrustServerCertificate=True";

        public Login()
        {
            InitializeComponent();
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            string user = tb_username.Text.Trim();
            string pass = tb_password.Text.Trim();

            
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show(
                    "Vui lòng nhập đầy đủ tài khoản và mật khẩu!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(strCon))
                {
                    conn.Open();

                   
                    string sql = @"
                        SELECT 1 
                        FROM [Login] 
                        WHERE username = @user 
                        AND pass_word = @pass";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", user);
                        cmd.Parameters.AddWithValue("@pass", pass);

                        object result = cmd.ExecuteScalar();

                        if (result != null)
                        {
                            MessageBox.Show(
                                "Đăng nhập thành công!",
                                "Thông báo",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information
                            );

                            QLSV f = new QLSV();
                            this.Hide();
                            f.ShowDialog();
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show(
                                "Sai tài khoản hoặc mật khẩu!",
                                "Lỗi",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error
                            );
                            tb_password.Clear();
                            tb_password.Focus();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi kết nối CSDL:\n" + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void bnt_Close_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                "Bạn có chắc muốn thoát?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            ) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void tb_username_TextChanged(object sender, EventArgs e)
        {
        }

        private void tb_password_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
