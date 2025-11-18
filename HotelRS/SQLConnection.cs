using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;


namespace HotelRS
{
    internal class SQLConnection
    {
        public static class SQLConnections
        {
            private static readonly string connectionString =
            "Data Source=YOUR_SERVER;Initial Catalog=HotelDB;Integrated Security=True";

            public static SqlConnection GetConnection()
            {
                return new SqlConnection(connectionString);
            }
        }
    }
}
