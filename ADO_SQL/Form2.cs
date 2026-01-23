using Microsoft.Data.SqlClient;

namespace ADO_SQL

{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }
        private bool IsExistId(int id)
        {
            using (SqlConnection conn = new SqlConnection(
                "Data Source=MSI;Initial Catalog=sale;User Id=sa;Password=sa;TrustServerCertificate=True"))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Customer WHERE Id = @id",
                    conn);

                cmd.Parameters.AddWithValue("@id", id);

                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
        private bool ValidateInput(bool isAdd)
        {
            if (string.IsNullOrWhiteSpace(tbId.Text))
            {
                MessageBox.Show("ID không được để trống");
                return false;
            }

            if (!int.TryParse(tbId.Text, out int id))
            {
                MessageBox.Show("ID phải là số");
                return false;
            }

            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                MessageBox.Show("Tên không được để trống");
                return false;
            }

            if (isAdd && IsExistId(id))
            {
                MessageBox.Show("ID đã tồn tại, vui lòng nhập ID khác");
                return false;
            }

            return true;
        }



        private void btEdit_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(false)) return;

            int idx = dgvCustomer.CurrentCell.RowIndex;

            using (SqlConnection conn = new SqlConnection(
                "Data Source=MSI;Initial Catalog=sale;User Id=sa;Password=sa;TrustServerCertificate=True"))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "UPDATE Customer SET Name = @name WHERE Id = @id",
                    conn);

                cmd.Parameters.AddWithValue("@id", int.Parse(tbId.Text));
                cmd.Parameters.AddWithValue("@name", tbName.Text);

                cmd.ExecuteNonQuery();
            }

            dgvCustomer.Rows[idx].Cells[1].Value = tbName.Text;
            MessageBox.Show("Sửa thành công");
        }
        private void btNew_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(true)) return;

            using (SqlConnection conn = new SqlConnection(
                "Data Source=MSI;Initial Catalog=sale;User Id=sa;Password=sa;TrustServerCertificate=True"))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Customer (Id, Name) VALUES (@id, @name)",
                    conn);

                cmd.Parameters.AddWithValue("@id", int.Parse(tbId.Text));
                cmd.Parameters.AddWithValue("@name", tbName.Text);

                cmd.ExecuteNonQuery();
            }

            dgvCustomer.Rows.Add(tbId.Text, tbName.Text);
            MessageBox.Show("Thêm thành công");
        }


        private void btDelete_Click(object sender, EventArgs e)
        {
            if (dgvCustomer.CurrentRow == null) return;

            DialogResult rs = MessageBox.Show(
                "Bạn có chắc muốn xóa không?",
                "Xác nhận",
                MessageBoxButtons.YesNo);

            if (rs == DialogResult.No) return;

            int id = Convert.ToInt32(dgvCustomer.CurrentRow.Cells[0].Value);

            using (SqlConnection conn = new SqlConnection(
                "Data Source=MSI;Initial Catalog=sale;User Id=sa;Password=sa;TrustServerCertificate=True"))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand(
                    "DELETE FROM Customer WHERE Id = @id",
                    conn);

                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }

            dgvCustomer.Rows.RemoveAt(dgvCustomer.CurrentRow.Index);
            MessageBox.Show("Xóa thành công");
        }


        private void Form2_Load(object sender, EventArgs e)
        {
            using (SqlConnection conn = new SqlConnection(
                "Data Source=MSI;Initial Catalog=sale;User Id=sa;Password=sa;TrustServerCertificate=True"))
            {
                conn.Open();

                SqlCommand cmd = new SqlCommand("SELECT * FROM Customer", conn);
                SqlDataReader reader = cmd.ExecuteReader();

                dgvCustomer.Rows.Clear();

                while (reader.Read())
                {
                    dgvCustomer.Rows.Add(reader.GetInt32(0), reader.GetString(1));
                }
            }
        }


        private void dgvCustomer_RowEnter(object sender, DataGridViewCellEventArgs e)
        {
            int idx = e.RowIndex;
            tbId.Text = dgvCustomer.Rows[idx].Cells[0].Value.ToString();
            tbName.Text = dgvCustomer.Rows[idx].Cells[1].Value.ToString();
        }

        private void btExit_Click(object sender, EventArgs e)
        {
           this.Close();
        }
    }
}

