using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Xml.Linq;

namespace SQL_helper
{
    public partial class UpdateContactForm : Form
    {
        readonly string connStr = SQL_CONN_ST.SQL_co;

        public UpdateContactForm()
        {
            InitializeComponent();
        }

        private void Update_DirectSQL(int id, string name, string phone)
        {
            string query = "UPDATE Contacts SET Name = @Name, Phone = @Phone WHERE ID = @ID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Phone", phone);
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                MessageBox.Show(rows > 0 ? "تم التعديل" : "لا يوجد سجل بهذا المعرف");
            }
        }

        private void Update_SP(int id, string name, string phone)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("UpdateContact", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Phone", phone);
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                MessageBox.Show(rows > 0 ? "تم التعديل" : "فشل التعديل");
            }
        }

        private void Update_UsingDataAdapter(int id, string newName, string newPhone)
        {
            string selectQuery = "SELECT * FROM Contacts WHERE ID = @ID";
            using (SqlDataAdapter da = new SqlDataAdapter(selectQuery, connStr))
            {
                da.SelectCommand.Parameters.AddWithValue("@ID", id);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("لا يوجد سجل");
                    return;
                }

                DataRow row = dt.Rows[0];
                row["Name"] = newName;
                row["Phone"] = newPhone;

                SqlCommandBuilder builder = new SqlCommandBuilder(da);
                da.Update(dt);
                MessageBox.Show("تم التعديل");
            }
        }

        private void Update_Repository(int id, string name, string phone)
        {
            ContactRepository repo = new ContactRepository();
            repo.UpdateContact(id, name, phone);       // بدون SP
            // repo.UpdateContactSP(id, name, phone);  // مع SP
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtID.Text, out int id))
            {
                string name = txtName.Text.Trim();
                string phone = txtPhone.Text.Trim();
                if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(phone))
                {
                    MessageBox.Show("الرجاء ملء الحقول");
                    return;
                }
                Update_DirectSQL(id, name, phone);  ///أختار يلي بدك ياه من فوق 
            }
            else
            {
                MessageBox.Show("أدخل معرف صحيح");
            }
        }
    }
}