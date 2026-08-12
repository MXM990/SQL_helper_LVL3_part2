using System;
using System.Windows.Forms;

namespace SQL_helper
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {

            //AddContactForm x = new AddContactForm();
            //x.ShowDialog();
            new AddContactForm().ShowDialog();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            new DeleteContactForm().ShowDialog();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            new UpdateContactForm().ShowDialog();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            new SearchContactForm().ShowDialog();
        }

        private void btnViewAll_Click(object sender, EventArgs e)
        {
            new ViewAllContactsForm().ShowDialog();
        }
    }
}