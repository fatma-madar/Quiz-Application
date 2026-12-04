using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace QuizApplication
{
    // Serves as the main navigation hub for authenticated students
    public partial class StudentDashboardForm : Form
    {
        // Initializes the student dashboard form components
        public StudentDashboardForm()
        {
            InitializeComponent();
        }

        // Populates the welcome message and displays a random motivational quote
        private void StudentDashboardForm_Load(object sender, EventArgs e)
        {
            // Display the user's full name if available in the session
            if (Helpers.Session.FullName != null)
            {
                lblWelcome.Text = $"Welcome, {Helpers.Session.FullName}!";
            }
            // Fallback greeting if the full name is missing
            else
            {
                lblWelcome.Text = "Welcome, Student!";
            }

            // Array of motivational quotes to display randomly
            string[] quotes = {
                "Knowledge is power!",
                "Every expert was once a beginner",
                "Challenge yourself today!",
                "Learning never exhausts the mind",
                "Success is the sum of small efforts"
            };

            // Select a random quote from the array
            Random rand = new Random();
            lblQuote.Text = quotes[rand.Next(quotes.Length)];
        }

        // Prompts for confirmation and handles the user logout process
        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to logout?",
                "Confirm Logout",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                // Clear the global session data to ensure security
                Helpers.Session.UserID = 0;
                Helpers.Session.Username = null;
                Helpers.Session.Role = null;

                // Navigate back to the welcome screen
                WelcomeScreen welcome = new WelcomeScreen();
                welcome.Show();

                this.Close();
            }
        }

        // Launches the quiz interface and hides the dashboard
        private void btnStartQuiz_Click(object sender, EventArgs e)
        {
            QuizForm quiz = new QuizForm();
            quiz.Show();
            this.Hide();
        }

        // Opens the score history screen and hides the dashboard
        private void btnScoreHistory_Click(object sender, EventArgs e)
        {
            ScoreHistoryForm history = new ScoreHistoryForm();
            history.Show();
            this.Hide();
        }

        // Opens the leaderboard screen and hides the dashboard
        private void btnLeaderboard_Click(object sender, EventArgs e)
        {
            LeaderboardForm leaderboard = new LeaderboardForm();
            leaderboard.Show();
            this.Hide();
        }
    }
}