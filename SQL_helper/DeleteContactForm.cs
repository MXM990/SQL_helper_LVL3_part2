using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SQL_helper
{
    public partial class DeleteContactForm : Form
    {
        readonly string connStr = SQL_CONN_ST.SQL_co;

        public DeleteContactForm()
        {
            InitializeComponent();
        }

        // حذف حسب المعرف – استعلام مباشر
        private void DeleteById_Direct(int id)
        {
            string query = "DELETE FROM Contacts WHERE ID = @ID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", id);
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                if (rows == 0)
                    MessageBox.Show("لا يوجد جهة اتصال بهذا المعرف");
                else
                    MessageBox.Show("تم الحذف");
            }
        }

        // حذف باستخدام إجراء مخزن
        private void DeleteById_SP(int id)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("DeleteContact", conn))
            {
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID", id);
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                MessageBox.Show(rows > 0 ? "تم الحذف" : "لا يوجد سجل");
            }
        }

        // حذف بالاسم (بالضبط) – لا ينصح به إن كان الاسم مكرراً
        private void DeleteByName_Exact(string name)
        {
            string query = "DELETE FROM Contacts WHERE Name = @Name";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Name", name);
                conn.Open();
                int rows = cmd.ExecuteNonQuery();
                MessageBox.Show($"تم حذف {rows} سجل(سجلات)");
            }
        }

        // حذف كل السجلات (استعلام مباشر)
        private void DeleteAll()
        {
            if (MessageBox.Show("هل أنت متأكد من حذف كل جهات الاتصال؟", "تأكيد", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string query = "DELETE FROM Contacts";
                using (SqlConnection conn = new SqlConnection(connStr))
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("تم حذف الكل");
            }
        }

        // حذف باستخدام Repository
        private void DeleteUsingRepository(int id)
        {
            ContactRepository repo = new ContactRepository();
            repo.DeleteById(id);          // بدون إجراء مخزن
            // repo.DeleteByIdSP(id);     // بإجراء مخزن
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (int.TryParse(txtID.Text, out int id))
            {
                DeleteById_Direct(id);       // غيّر هنا لتجربة الطرق المختلفة
            }
            else
            {
                MessageBox.Show("أدخل معرف صحيح");
            }
        }
    }
}