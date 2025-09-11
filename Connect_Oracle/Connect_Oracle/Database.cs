using Oracle.ManagedDataAccess.Client;
using System;
using System.IO;
using System.Linq;

namespace Connect_Oracle
{
    public class Database
    {
        public static OracleConnection Conn;

        public static string Host;
        public static string Port;
        public static string Sid;
        public static string User;
        public static string Password;

        public static void Set_Database(string host, string port, string sid, string user, string password)
        {
            Database.Host = host;
            Database.Port = port;
            Database.Sid = sid;
            Database.User = user;
            Database.Password = password;
        }

        public static bool Connect()
        {
            var file_path = "F:\\Tài liệu\\Bài tập\\BMCSDL\\Connect_Oracle\\Connect_Oracle\\Account.txt";
            GetHostInfo(file_path);

            string connsys = "";
            try
            {
                if (User.ToUpper().Trim().Equals("SYS"))
                {
                    connsys = ";DBA Privilege=SYSDBA";
                }

                string connString = "Data Source=(DESCRIPTION=(ADDRESS = (PROTOCOL = TCP)(HOST = " + Host + ")(PORT = " + Port + "))(CONNECT_DATA = (SERVER = DEDICATED)(SERVICE_NAME = " + Sid + ")));User ID=" + User + "; Password =" + Password + connsys;

                Conn = new OracleConnection();
                Conn.ConnectionString = connString;
                Conn.Open();

                return true;
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        public static OracleConnection Get_Connect()
        {
            if (Conn == null)
            {
                Connect();
            }
            return Conn;
        }

        private static void GetHostInfo(string file_name)
        {
            try
            {
                var dict = File.ReadAllLines(file_name)
                    .Where(line => line.Contains(":"))
                    .Select(line => line.Split(':'))
                    .ToDictionary(parts => parts[0].ToLower().Trim(), parts => parts[1]);

                var host = dict["host"];
                var port = dict["port"];
                var sid = dict["sid"];
                var user = dict["user"];
                var pass = dict["pass"];

                Set_Database(host, port, sid, user, pass);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error reading config file: {ex.Message}");
            }
        }
    }
}
