using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Text;

namespace Billiardsclubmanagement.DAL
{
    public class DBConnection
    {
        private static readonly string connectionString =
            @"Data Source=.\SQLExpress;Initial Catalog=BilliardsDB;Integrated Security=True;TrustServerCertificate=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(connectionString);
        }
    }
}
