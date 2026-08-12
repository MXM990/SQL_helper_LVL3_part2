using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace SQL_helper
{
    public class ContactRepository
    {
        readonly string connStr = SQL_CONN_ST.SQL_co;

        // إضافة (بدون إجراء مخزن)
        public void AddContact(string name, string phone)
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

        // إضافة باستخدام إجراء مخزن
        public void AddContactSP(string name, string phone)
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

        // حذف حسب المعرف (بدون إجراء مخزن)
        public void DeleteById(int id)
        {
            string query = "DELETE FROM Contacts WHERE ID = @ID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // حذف باستخدام إجراء مخزن
        public void DeleteByIdSP(int id)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("DeleteContact", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // تعديل (بدون إجراء مخزن)
        public void UpdateContact(int id, string name, string phone)
        {
            string query = "UPDATE Contacts SET Name = @Name, Phone = @Phone WHERE ID = @ID";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Phone", phone);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // تعديل باستخدام إجراء مخزن
        public void UpdateContactSP(int id, string name, string phone)
        {
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlCommand cmd = new SqlCommand("UpdateContact", conn))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@ID", id);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Phone", phone);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // جلب جميع جهات الاتصال (إلى DataTable)
        public DataTable GetAllContacts()
        {
            string query = "SELECT * FROM Contacts ORDER BY Name";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
            {
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // جلب جميع جهات الاتصال باستخدام DataReader
        public DataTable GetAllContactsReader()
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
            return dt;
        }

        // بحث بالاسم (LIKE) - يرجع DataTable
        public DataTable SearchByName(string name)
        {
            string query = "SELECT * FROM Contacts WHERE Name LIKE '%' + @Name + '%'";
            using (SqlConnection conn = new SqlConnection(connStr))
            using (SqlDataAdapter da = new SqlDataAdapter(query, conn))
            {
                da.SelectCommand.Parameters.AddWithValue("@Name", name);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        // بحث بالاسم باستخدام إجراء مخزن
        public DataTable SearchByNameSP(string name)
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
    }
}