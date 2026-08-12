using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SQL_helper
{
    public partial class SearchContactForm : Form
    {
        readonly string connStr = SQL_CONN_ST.SQL_co;

        public SearchContactForm()
        {
            InitializeComponent();
        }

        private DataTable SearchByName_Like(string name)
        {
            string query = "SELECT * FROM Contacts WHERE Name LIKE '%' + @Name + '%'";
            using (SqlDataAdapter da = new SqlDataAdapter(query, connStr))
            {
                da.SelectCommand.Parameters.AddWithValue("@Name", name);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        private DataTable SearchByName_SP(string name)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("SearchByName", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Name", name);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        private DataTable SearchByNameAndPhone(string name, string phone)
        {
            string query = "SELECT * FROM Contacts WHERE Name LIKE @Name AND Phone LIKE @Phone";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
            {
                da.SelectCommand.Parameters.AddWithValue("@Name", "%" + name + "%");
                da.SelectCommand.Parameters.AddWithValue("@Phone", "%" + phone + "%");
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        private void Search_UsingReader(string name)
        {
            string query = "SELECT * FROM Contacts WHERE Name LIKE @Name";
            DataTable dt = new DataTable();
            dt.Columns.Add("ID", typeof(int));
            dt.Columns.Add("Name", typeof(string));
            dt.Columns.Add("Phone", typeof(string));

            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Name", "%" + name + "%");
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        dt.Rows.Add(reader["ID"], reader["Name"], reader["Phone"]);
                    }
                }
            }
            dataGridView1.DataSource = dt;
        }

        private void Search_UsingRepository(string name)
        {
            ContactRepository repo = new ContactRepository();
            dataGridView1.DataSource = repo.SearchByName(name);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim();
            if (keyword.Length == 0)
            {
                MessageBox.Show("أدخل كلمة للبحث");
                return;
            }

            // اختر إحدى طرق البحث
            dataGridView1.DataSource = SearchByName_Like(keyword);
            // أو: Search_UsingReader(keyword);
            // أو: Search_UsingRepository(keyword);
        }
    }
}