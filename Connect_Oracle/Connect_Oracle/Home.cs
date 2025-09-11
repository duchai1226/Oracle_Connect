using System;
using System.Windows.Forms;

namespace Connect_Oracle
{
    public partial class Home : Form
    {
        private readonly Login LoginForm;

        public Home(Login login)
        {
            InitializeComponent();
            LoginForm = login;
        }

        private void Home_Load(object sender, EventArgs e)
        {
            label_name_emp.Text = "Tên nhân viên: " + "";
            label_time.Text = "Thời gian làm việc:" + "";
        }

        private void Home_FormClosed(object sender, FormClosedEventArgs e)
        {
            LoginForm.Show();
        }
    }
}
