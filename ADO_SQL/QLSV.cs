using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO; 
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Excel = Microsoft.Office.Interop.Excel;

namespace ADO_SQL
{

    public partial class QLSV : Form
    {
        string mssvCu = "";
        string strCon = "Data Source=MSI;Initial Catalog=QLSV;User Id=sa;Password=sa;TrustServerCertificate=True";

        public QLSV()
        {
            InitializeComponent();
        }

        private void QLSV_Load(object sender, EventArgs e)
        {
            date_sv.MaxDate = DateTime.Now.AddYears(-18); 
            date_sv.MinDate = DateTime.Now.AddYears(-65); 
            LoadData();
        }
        private bool IsMSSVDuplicateForUpdate(string currentMSSV)
        {
            using (SqlConnection conn = new SqlConnection(strCon))
            {
                conn.Open();
               

                string sql = "SELECT COUNT(*) FROM SINHVIEN WHERE MSSV = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", currentMSSV);

                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
        private bool ValidateData()
        {
          
            if (string.IsNullOrWhiteSpace(tb_id.Text) || string.IsNullOrWhiteSpace(tb_name.Text) ||
                string.IsNullOrWhiteSpace(tb_class.Text) || string.IsNullOrWhiteSpace(cb_khoa.Text) ||
                string.IsNullOrWhiteSpace(tb_course.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin, không được bỏ trống trường nào!", "Thông báo");
                return false;
            }

         
            if (tb_id.Text.Length != 10)
            {
                MessageBox.Show("Mã số sinh viên phải đúng 10 ký tự!", "Lỗi định dạng");
                return false;
            }

           
            if (tb_name.Text.Length > 256)
            {
                MessageBox.Show("Họ tên không được vượt quá 256 ký tự!", "Lỗi định dạng");
                return false;
            }

          
            if (!System.Text.RegularExpressions.Regex.IsMatch(tb_name.Text, @"^[a-zA-ZÀ-ỹ\s]+$"))
            {
                MessageBox.Show("Họ tên chỉ được chứa ký tự chữ, không chứa số và ký tự đặc biệt!", "Lỗi định dạng");
                return false;
            }

            DateTime ngayHienTai = DateTime.Now;
            int tuoi = ngayHienTai.Year - date_sv.Value.Year;

            if (date_sv.Value.Date > ngayHienTai.AddYears(-tuoi)) tuoi--;

            if (tuoi < 18 || tuoi > 65)
            {
                MessageBox.Show($"Tuổi sinh viên hiện tại là {tuoi}. " +
                                "Quy định tuổi phải từ 18 đến 65!", "Lỗi ràng buộc tuổi");
                return false;
            }

            return true;
        }
        private bool IsMSSVExists(string mssv)
        {
            using (SqlConnection conn = new SqlConnection(strCon))
            {
                conn.Open();
                string sql = "SELECT COUNT(*) FROM SINHVIEN WHERE MSSV = @id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", mssv);
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(strCon))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(@"
                    SELECT HinhAnh, MSSV, HoTen, Lop, Khoa, NgaySinh, GioiTinh, KhoaHoc
                    FROM SINHVIEN", conn);

                    SqlDataReader reader = cmd.ExecuteReader();
                    dgv_QLSV.Rows.Clear();

                    while (reader.Read())
                    {
                        Image img = null;
                        if (!reader.IsDBNull(0))
                        {
                            byte[] bytes = (byte[])reader[0];
                            using (MemoryStream ms = new MemoryStream(bytes))
                            {
                                img = Image.FromStream(ms);
                            }
                        }

                        dgv_QLSV.Rows.Add(
                            img,
                            reader.GetValue(1),
                            reader.GetString(2),
                            reader.GetString(3),
                            reader.GetString(4),
                            reader.GetDateTime(5).ToString("dd/MM/yyyy"),
                            reader.GetString(6),
                            reader.GetString(7)
                        );
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        private byte[] ImageToByteArray(Image image)
        {
            if (image == null) return null;
            using (MemoryStream ms = new MemoryStream())
            {
                Bitmap bmp = new Bitmap(image);
                bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                return ms.ToArray();
            }
        }

        private void dgv_QLSV_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgv_QLSV.Rows[e.RowIndex];
            mssvCu = row.Cells[1].Value?.ToString();
            tb_id.Text = row.Cells[1].Value?.ToString();
            tb_name.Text = row.Cells[2].Value?.ToString();
            tb_class.Text = row.Cells[3].Value?.ToString();
            cb_khoa.Text = row.Cells[4].Value?.ToString();

            if (row.Cells[5].Value != null)
            {

                DateTime dt;
                if (DateTime.TryParseExact(row.Cells[5].Value.ToString(), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out dt))
                    date_sv.Value = dt;
            }

            string gioiTinh = row.Cells[6].Value?.ToString();
            if (gioiTinh == "Nam") rdo_Nam.Checked = true;
            else if (gioiTinh == "Nữ") rdo_Nu.Checked = true;

            tb_course.Text = row.Cells[7].Value?.ToString();

            if (row.Cells[0].Value != null)
                pictureBox1.Image = (Image)row.Cells[0].Value;
            else
                pictureBox1.Image = null;
            tb_id.Text = mssvCu;
        }

        private void btn_pic_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    pictureBox1.Image = Image.FromFile(ofd.FileName);
                }
            }
        }

        private void bnt_Them_Click(object sender, EventArgs e)
        {
            if (!ValidateData()) return; 

            if (IsMSSVExists(tb_id.Text)) 
            {
                MessageBox.Show("Mã số sinh viên này đã tồn tại trong hệ thống!", "Lỗi trùng lặp");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(strCon))
                {
                    conn.Open();
                    string sql = "INSERT INTO SINHVIEN (HinhAnh, MSSV, HoTen, Lop, Khoa, NgaySinh, GioiTinh, KhoaHoc) " +
                                 "VALUES (@img, @id, @name, @lop, @khoa, @ns, @gt, @kh)";
                    SqlCommand cmd = new SqlCommand(sql, conn);

                    cmd.Parameters.AddWithValue("@img", (object)ImageToByteArray(pictureBox1.Image) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@id", tb_id.Text);
                    cmd.Parameters.AddWithValue("@name", tb_name.Text);
                    cmd.Parameters.AddWithValue("@lop", tb_class.Text);
                    cmd.Parameters.AddWithValue("@khoa", cb_khoa.Text);
                    cmd.Parameters.AddWithValue("@ns", date_sv.Value);
                    cmd.Parameters.AddWithValue("@gt", rdo_Nam.Checked ? "Nam" : "Nữ");
                    cmd.Parameters.AddWithValue("@kh", tb_course.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Thêm sinh viên thành công!");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm: " + ex.Message);
            }
        }
        private void bnt_Edit_Click(object sender, EventArgs e)
        {
            if (!ValidateData()) return;

            string mssvMoi = tb_id.Text.Trim();

            // KIỂM TRA TRÙNG KHI SỬA:
            // Nếu người dùng thay đổi MSSV sang một mã mới
            if (mssvMoi != mssvCu)
            {
                if (IsMSSVExists(mssvMoi)) // Hàm IsMSSVExists bạn đã viết ở bước trước
                {
                    MessageBox.Show("Mã sinh viên mới này đã tồn tại ở một sinh viên khác!", "Lỗi trùng lặp");
                    return;
                }
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(strCon))
                {
                    conn.Open();
                    // Sử dụng mssvCu trong mệnh đề WHERE để định danh đúng dòng cần sửa trong DB
                    string sql = @"UPDATE SINHVIEN 
                         SET MSSV=@mssvMoi, HinhAnh=@img, HoTen=@name, Lop=@lop, Khoa=@khoa, 
                             NgaySinh=@ns, GioiTinh=@gt, KhoaHoc=@kh 
                         WHERE MSSV=@mssvCu";

                    SqlCommand cmd = new SqlCommand(sql, conn);
                    cmd.Parameters.AddWithValue("@mssvMoi", mssvMoi);
                    cmd.Parameters.AddWithValue("@mssvCu", mssvCu);
                    cmd.Parameters.AddWithValue("@img", (object)ImageToByteArray(pictureBox1.Image) ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@name", tb_name.Text);
                    cmd.Parameters.AddWithValue("@lop", tb_class.Text);
                    cmd.Parameters.AddWithValue("@khoa", cb_khoa.Text);
                    cmd.Parameters.AddWithValue("@ns", date_sv.Value);
                    cmd.Parameters.AddWithValue("@gt", rdo_Nam.Checked ? "Nam" : "Nữ");
                    cmd.Parameters.AddWithValue("@kh", tb_course.Text);

                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Cập nhật thành công!");
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }
        private void bnt_Delete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(tb_id.Text)) return;

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa sinh viên này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(strCon))
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("DELETE FROM SINHVIEN WHERE MSSV=@id", conn);
                        cmd.Parameters.AddWithValue("@id", tb_id.Text);
                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Đã xóa sinh viên!");
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                }
            }
        }

        private void btn_Close_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        private void lb_name_Click(object sender, EventArgs e) { }
        private void lb_id_Click(object sender, EventArgs e) { }
        private void pictureBox1_Click(object sender, EventArgs e) { }
        private void tb_class_TextChanged(object sender, EventArgs e) { }
        private void pictureBox1_Click_1(object sender, EventArgs e) { }

        private void btn_export_Click(object sender, EventArgs e)
        {
          
                if (dgv_QLSV.Rows.Count > 0)
                {
                    try
                    {
                       
                        Microsoft.Office.Interop.Excel.Application excelApp = new Microsoft.Office.Interop.Excel.Application();
                        excelApp.Application.Workbooks.Add(Type.Missing);

                       
                        for (int i = 1; i < dgv_QLSV.Columns.Count; i++)
                        {
                            excelApp.Cells[1, i] = dgv_QLSV.Columns[i].HeaderText;
                        }

                      
                        for (int i = 0; i < dgv_QLSV.Rows.Count; i++)
                        {
                            for (int j = 1; j < dgv_QLSV.Columns.Count; j++)
                            {
                                if (dgv_QLSV.Rows[i].Cells[j].Value != null)
                                {
                                    excelApp.Cells[i + 2, j] = dgv_QLSV.Rows[i].Cells[j].Value.ToString();
                                }
                            }
                        }

                       
                        excelApp.Columns.AutoFit();

                       
                        excelApp.Visible = true;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi xuất Excel: " + ex.Message);
                    }
                }
                else
                {
                    MessageBox.Show("Không có dữ liệu để xuất!", "Thông báo");
                }
            }
    }
}