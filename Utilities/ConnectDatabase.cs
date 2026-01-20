using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QLHocTapSinhVien.Utilities
{
    internal class ConnectDatabase
    {
        string connectionString = "Data Source=DESKTOP-FGU7CCM;Initial Catalog=QLHocTapSinhVien;Integrated Security=True";
        public SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
