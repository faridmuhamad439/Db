using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32.SafeHandles;
using MySqlConnector;

namespace Db.Model
{
    internal class Connection
    {
        public MySqlCommand cmd;
        public DataSet ds;
        public MySqlDataAdapter da;

        public MySqlConnection GetConn()
        {
            MySqlConnection conn = new MySqlConnection();
            conn.ConnectionString = "server=localhost;user=root;database=db_form";
            try
            {
                conn.Open();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Filed Connection" + ex.Message);
            }
            return conn;

        }
    }
}