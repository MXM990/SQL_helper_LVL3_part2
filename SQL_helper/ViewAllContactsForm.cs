using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SQL_helper
{
    public partial class ViewAllContactsForm : Form
    {
        readonly string connStr = SQL_CONN_ST.SQL_co;

        public ViewAllContactsForm()
        {
            InitializeComponent();
            this.Load += ViewAllContactsForm_Load;
        }

        private void ViewAllContactsForm_Load(object sender, EventArgs e)
        {
            LoadData_UsingDataAdapter();
        }

        private void LoadData_UsingDataAdapter()
        {
            string query = "SELECT * FROM Contacts ORDER BY Name";
            using (SqlDataAdapter da = new SqlDataAdapter(query, connStr))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                dataGridView1.DataSource = dt;
            }
        }

        private void LoadData_UsingReader()
        {
            DataTable dt = new DataTable();
            string query = "SELECT * FROM Contacts ORDER BY Name";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    dt.Load(reader);   
                }
            }
            dataGridView1.DataSource = dt;
        }

        private void LoadData_UsingSP()
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("GetAllContacts", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridView1.DataSource = dt;
                }
            }
        }

        private void LoadData_UsingRepository()
        {
            ContactRepository repo = new ContactRepository();
            dataGridView1.DataSource = repo.GetAllContacts();
        }
    }
}