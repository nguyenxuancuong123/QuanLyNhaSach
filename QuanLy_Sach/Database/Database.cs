using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Web_01
{
    internal class Database
    {
        public static SqlConnection GetConnection()
        {
            string connString = "Data Source=DESKTOP-LBQCSK4\\SQLEXPRESS01; Initial Catalog=QLNhaSach;Integrated Security=True";
            return new SqlConnection(connString);
        }
    }
}
