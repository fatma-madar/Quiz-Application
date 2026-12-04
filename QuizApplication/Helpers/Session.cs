namespace QuizApplication.Helpers
{
    public static class Session
    {
        // خصائص لحفظ بيانات المستخدم الحالي
        public static int UserID { get; set; }
        public static string Username { get; set; }
        public static string Role { get; set; } // "Admin" أو "Student"
        public static string FullName { get; set; }

        // دالة لتفريغ البيانات عند تسجيل الخروج
        public static void Clear()
        {
            UserID = 0;
            Username = null;
            Role = null;
            FullName = null;
        }
    }
}