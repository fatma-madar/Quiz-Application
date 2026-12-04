using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace QuizApplication
{
    public partial class StudentDashboardForm : Form
    {
        public StudentDashboardForm()
        {
            InitializeComponent();
        }

        private void StudentDashboardForm_Load(object sender, EventArgs e)
        {
            //welcome according to student name
            if (Helpers.Session.FullName != null)
            {
                lblWelcome.Text = $"Welcome, {Helpers.Session.FullName}!";
            }
            else
            {
                lblWelcome.Text = "Welcome, Student!";
            }

            // 3. إضافة جملة تحفيزية عشوائية في label1
            string[] quotes = {
    "Knowledge is power!",
    "Every expert was once a beginner",
    "Challenge yourself today!",
    "Learning never exhausts the mind",
    "Success is the sum of small efforts"
};
            Random rand = new Random();
            lblQuote.Text = quotes[rand.Next(quotes.Length)];
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // تأكيد الخروج
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // مسح بيانات الجلسة
                Helpers.Session.Clear();

                // فتح شاشة تسجيل الدخول وإغلاق هذه الشاشة
                LoginForm loginForm = new LoginForm();
                loginForm.Show();
                this.Hide(); // أو this.Close();
            }
        }

        private void btnStartQuiz_Click(object sender, EventArgs e)
        {
            QuizForm quiz = new QuizForm();
            quiz.Show();
            this.Hide();
        }

        private void btnScoreHistory_Click(object sender, EventArgs e)
        {
  

            ScoreHistoryForm history = new ScoreHistoryForm();
            history.Show();
            this.Hide();
        }

        private void btnLeaderboard_Click(object sender, EventArgs e)
        {
               LeaderboardForm leaderboard = new LeaderboardForm();
            leaderboard.Show();
            this.Hide();
        }
    }
}
