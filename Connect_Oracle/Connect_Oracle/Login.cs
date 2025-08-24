using Oracle.ManagedDataAccess.Client;
using System.Windows.Forms;

namespace Connect_Oracle
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        bool Check_Texbox(string host, string port, string sid, string user, string pass)
        {
            if (host == "")
            {
                MessageBox.Show("Chưa điền thông tin Host");
                txt_host.Focus();
                return false;
            }
            else if (port == "")
            {
                MessageBox.Show("Chưa điền thông tin Port");
                txt_port.Focus();
                return false;
            }
            else if (sid == "")
            {
                MessageBox.Show("Chưa điền thông tin Sid");
                txt_sid.Focus();
                return false;
            }
            else if (user == "")
            {
                MessageBox.Show("Chưa điền thông tin User");
                txt_user.Focus();
                return false;
            }
            else if (pass == "")
            {
                MessageBox.Show("Chưa điền thông tin Password");
                txt_pass.Focus();
                return false;
            }
            else
            {
                return true;
            }
        }

        private void btn_login_Click(object sender, System.EventArgs e)
        {
            string host = txt_host.Text;
            string port = txt_port.Text;
            string sid = txt_sid.Text;
            string user = txt_user.Text;
            string pass = txt_pass.Text;

            if (Check_Texbox(host, port, sid, user, pass))
            {
                Database.Set_Database(host, port, sid, user, pass);
                if (Database.Connect())
                {
                    OracleConnection c = Database.Get_Connect();
                    MessageBox.Show("Đăng nhập thành công \n ServerVersion: " + c.ServerVersion);
                }
                else
                {
                    MessageBox.Show("Đăng nhập thất bại");
                }
            }
        }
    }
}
