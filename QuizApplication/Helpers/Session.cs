namespace QuizApplication.Helpers
{
    // Stores the currently logged-in user's information across the application
    public static class Session
    {
        // Unique identifier of the logged-in user from the database
        public static int UserID { get; set; }

        // Username entered at login
        public static string Username { get; set; }

        // User role, either "Admin" or "Student"
        public static string Role { get; set; }

        // Full name of the user as stored in the database
        public static string FullName { get; set; }

        // Resets all session data when the user logs out
        public static void Clear()
        {
            UserID = 0;
            Username = null;
            Role = null;
            FullName = null;
        }
    }
}