using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;

namespace UngDungQLKS
{
    class ConnSQL
    {
        private static string strconn = @"VH\SQLEXPRESS;Initial Catalog=QLKS;Integrated Security=True;Encrypt=True;Trust Server Certificate=True";
        public static SqlConnection GetSqlConnection()
        {
            return new SqlConnection(strconn);
        }
    }
}
