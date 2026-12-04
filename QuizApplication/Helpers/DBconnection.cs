using System.Configuration;
using System.Data.SqlClient;

namespace QuizApplication.Helpers
{
    public static class DBConnection
    {
        public static SqlConnection GetConnection()
        {
            // جلب سلسلة الاتصال من ملف App.config باستخدام الاسم "QuizDB"
            string connString = ConfigurationManager.ConnectionStrings["QuizDB"].ConnectionString;
            return new SqlConnection(connString);
        }
    }
}