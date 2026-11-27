using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Configuration;

namespace QuizApplication
{
    public static class DBConnection
    {
        public static SqlConnection GetConnection()
        {
            string connectionString =
             ConfigurationManager.ConnectionStrings["QuizDB"].ConnectionString;

            return new SqlConnection(connectionString);
        }
    }
}
