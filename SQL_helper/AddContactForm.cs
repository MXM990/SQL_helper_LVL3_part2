using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Xml.Linq;

namespace SQL_helper
{
    public partial class AddContactForm : Form
    {
        readonly string connStr = SQL_CONN_ST.SQL_co;

        public AddContactForm()
        {
            InitializeComponent();
        }

    
        // الطريقة 1: إضافة مباشرة باستعلام SQL مع بارامترات (AddWithValue)
        private void Add_DirectSQL_AddWithValue(string name, string phone)
        {
            string query = "INSERT INTO Contacts (Name, Phone) VALUES (@Name, @Phone)";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Phone", phone);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // الطريقة 2: إضافة مباشرة مع تحديد نوع البارامتر صراحة (الأفضل أداءً)
        private void Add_DirectSQL_TypedParams(string name, string phone)
        {
            string query = "INSERT INTO Contacts (Name, Phone) VALUES (@Name, @Phone)";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.Add(new SqlParameter("@Name", SqlDbType.NVarChar, 100) { Value = name });
                cmd.Parameters.Add(new SqlParameter("@Phone", SqlDbType.NVarChar, 20) { Value = phone });
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // الطريقة 3: استخدام إجراء مخزن (AddContact)
        private void Add_UsingStoredProcedure(string name, string phone)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("AddContact", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Phone", phone);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // الطريقة 4: استخدام كائن DataAdapter مع DataTable
        private void Add_UsingDataAdapter(string name, string phone)
        {
            string selectQuery = "SELECT * FROM Contacts WHERE 1=0"; // إرجاع مخطط فارغ
            using (SqlDataAdapter da = new SqlDataAdapter(selectQuery, connStr))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);

                DataRow newRow = dt.NewRow();
                newRow["Name"] = name;
                newRow["Phone"] = phone;
                dt.Rows.Add(newRow);

                // إنشاء أوامر الإدراج التلقائي
                SqlCommandBuilder builder = new SqlCommandBuilder(da);
                da.Update(dt);
            }
        }

        // الطريقة 5: استخدام معاملات (Transaction) لضمان التمام
        private void Add_WithTransaction(string name, string phone)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                using (SqlTransaction trans = conn.BeginTransaction())
                {
                    try
                    {
                        string query = "INSERT INTO Contacts (Name, Phone) VALUES (@Name, @Phone)";
                        using (SqlCommand cmd = new SqlCommand(query, conn, trans))
                        {
                            cmd.Parameters.AddWithValue("@Name", name);
                            cmd.Parameters.AddWithValue("@Phone", phone);
                            cmd.ExecuteNonQuery();
                        }
                        trans.Commit();
                    }
                    catch
                    {
                        trans.Rollback();
                        throw;
                    }
                }
            }
        }

        // الطريقة 6: عبر كلاس مستقل (ContactRepository - سنعرفه لاحقاً)
        // نفسو يلي عملناه
        private void Add_UsingRepository(string name, string phone)
        {
            ContactRepository repo = new ContactRepository();
            repo.AddContact(name, phone);            // بدون إجراء مخزن
            // repo.AddContactSP(name, phone);      // باستخدام إجراء مخزن
        }

        // معالج زر الإضافة: ينفّذ إحدى الطرق حسب اختيار المستخدم
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(phone))
            {
                MessageBox.Show("الرجاء إدخال الاسم ورقم الهاتف");
                return;
            }

           
            Add_DirectSQL_AddWithValue(name, phone);

            // اما يلي فوق او واحد من هدول
            // Add_DirectSQL_TypedParams(name, phone);
            // Add_UsingStoredProcedure(name, phone);
            // Add_UsingDataAdapter(name, phone);
            // Add_WithTransaction(name, phone);
            // Add_UsingRepository(name, phone);

            MessageBox.Show("تمت الإضافة بنجاح");
            txtName.Clear();
            txtPhone.Clear();
        }
    }
}