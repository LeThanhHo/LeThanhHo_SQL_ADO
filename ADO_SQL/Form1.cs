using Microsoft.Data.SqlClient;

namespace ADO_SQL

{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btEdit_Click(object sender, EventArgs e)
        {

            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = (
      "Data Source=MSI;Initial Catalog=sale;User Id=sa;Password=sa;TrustServerCertificate=True"
  );

            conn.Open();

            SqlCommand cmd = new SqlCommand(
                "update  Customer set Name = 'Nguyen Thanh Cong'  where id = 2",
                conn
            );

            cmd.ExecuteNonQuery();


            conn.Close();
        }

        private void btNew_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection(
      "Data Source=MSI;Initial Catalog=sale;User Id=sa;Password=sa;TrustServerCertificate=True"
  );

            conn.Open();

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Customer VALUES (3, N'Nguyễn Khắc Triệu')",
                conn
            );

            cmd.ExecuteNonQuery();


            conn.Close();
        }

        private void btDelete_Click(object sender, EventArgs e)
        {

            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = (
      "Data Source=MSI;Initial Catalog=sale;User Id=sa;Password=sa;TrustServerCertificate=True"
  );

            conn.Open();

            SqlCommand cmd = new SqlCommand(
                "delete from Customer" +
                " where id = 3",
                conn
            );

            cmd.ExecuteNonQuery();


            conn.Close();
        }

        private void btRead_Click(object sender, EventArgs e)
        {

            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = (
      "Data Source=MSI;Initial Catalog=sale;User Id=sa;Password=sa;TrustServerCertificate=True"
  );

            conn.Open();

            SqlCommand cmd = new SqlCommand(
                "select * from customer ",
                conn
            );

            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.HasRows)
            {
                while (reader.Read())
                {
                    dgvCustomer.Rows.Add(reader.GetInt32(0), reader.GetString(1));
                }


                conn.Close();
            }
        }
    }
}

