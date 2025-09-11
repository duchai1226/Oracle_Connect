using Oracle.ManagedDataAccess.Client;
using System;
using System.IO;
using System.Windows.Forms;

namespace Connect_Oracle
{
    public partial class Login : Form
    {

        OracleConnection conn = null;
        public Login()
        {
            InitializeComponent();
            conn = Database.Get_Connect();
        }

        private void LogQuery(string message)
        {
            string logMessage = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss}: {message}\n";
            File.AppendAllText("F:\\Tài liệu\\Bài tập\\BMCSDL\\Connect_Oracle\\Connect_Oracle\\sql_log.txt", logMessage);
        }

        private bool Check_Texbox(string user, string pass)
        {
            if (string.IsNullOrEmpty(user))
            {
                MessageBox.Show("Chưa điền thông tin User", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_user.Focus();
                LogQuery("Input Error: Username is empty");
                return false;
            }
            if (string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Chưa điền thông tin Password", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txt_pass.Focus();
                LogQuery("Input Error: Password is empty");
                return false;
            }
            return true;
        }

        private void btn_login_Click(object sender, EventArgs e)
        {
            string user = txt_user.Text.Trim();
            string pass = txt_pass.Text.Trim();
            string key = user + pass;

            LogQuery($"Input: user=[{user}], pass=[{pass}], secretKey=[{key}]");
            if (!Check_Texbox(user, pass))
                return;

            try
            {
                LogQuery("Database connection opened");

                // Kiểm tra đăng nhập với truy vấn trực tiếp (để debug)
                string query = "SELECT COUNT(*) AS count FROM employees WHERE user_name = :e_user AND password = encrypt_password(:e_pass,:e_key)";
                LogQuery($"Executing direct query: {query}");
                var cmd = new OracleCommand(query, conn);
                cmd.Parameters.Add("e_user", OracleDbType.Varchar2).Value = user;
                cmd.Parameters.Add("e_pass", OracleDbType.Varchar2).Value = pass;
                cmd.Parameters.Add("e_key", OracleDbType.Varchar2).Value = key;

                int count = 0;
                try
                {
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            count = Convert.ToInt32(reader["count"]);
                            LogQuery($"Direct query result: COUNT = {count}");
                        }
                    }
                }
                catch (OracleException ex)
                {
                    string errorMsg = $"Direct query failed: {query}\nError: {ex.Message}\nError Code: {ex.Number}";
                    LogQuery(errorMsg);
                    MessageBox.Show(errorMsg, "Direct Query Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                if (count > 0)
                {
                    LogQuery($"Login successful for user: {user}");
                    this.Hide();
                    var home = new Home(this);
                    home.Show();
                }
                else
                {
                    LogQuery($"Login successful for user: {user}");
                    MessageBox.Show("Sai tài khoản hoặc mật khẩu, vui lòng kiểm tra lại!", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }

            }
            catch (OracleException ex)
            {
                string errorMsg = $"Database error: {ex.Message}\nError Code: {ex.Number}";
                LogQuery(errorMsg);
                MessageBox.Show(errorMsg, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                string errorMsg = $"Unexpected error: {ex.Message}";
                LogQuery(errorMsg);
                MessageBox.Show(errorMsg, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (conn != null && conn.State == System.Data.ConnectionState.Open)
                {
                    LogQuery("Database connection closed");
                }
            }
        }

        private void Login_FormClosed(object sender, FormClosedEventArgs e)
        {
            conn.Close();
        }
    }
}