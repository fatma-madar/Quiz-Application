using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuizApplication
{
    // Displays the final quiz results, including the score, time taken, and pass/fail status
    public partial class ResultForm : Form
    {
        // Stores the number of correctly answered questions
        public int Score { get; set; }

        // Stores the total number of questions in the quiz
        public int TotalQuestions { get; set; }

        // Stores the total time taken by the student to complete the quiz
        public int TimeTakenSeconds { get; set; }

        // Initializes the result form components
        public ResultForm()
        {
            InitializeComponent();
        }

        // Calculates the final percentage, updates the UI with the score and time, and displays the pass or fail status
        private void ResultForm_Load(object sender, EventArgs e)
        {
            // Calculate the score percentage, defaulting to 0 if there are no questions
            int percentage = TotalQuestions > 0 ? (Score * 100 / TotalQuestions) : 0;

            // Determine if the user passed based on a 50% threshold
            bool passed = percentage >= 50;

            // Display the raw score out of the total number of questions
            lblScore.Text = $"Score: {Score}/{TotalQuestions}";

            // Update the progress bar to visually reflect the percentage
            progressBarScore.Value = percentage;

            // Format and display the total time taken in minutes and seconds
            int minutes = TimeTakenSeconds / 60;
            int seconds = TimeTakenSeconds % 60;
            lblTime.Text = $"Time: {minutes:D2}:{seconds:D2}";

            // Display the current date of the quiz attempt
            lblDate.Text = $"Date: {DateTime.Now:MMM dd, yyyy}";

            // Configure the UI elements for a passing result
            if (passed)
            {
                lblCongrats.Text = " Quiz Completed!";
                lblStatus.Text = "Status: Passed ";
                lblStatus.ForeColor = ColorTranslator.FromHtml("#2E7D32");
            }
            // Configure the UI elements for a failing result
            else
            {
                lblCongrats.Text = "Better luck next time!";
                lblStatus.Text = "Status: Failed ";
                lblStatus.ForeColor = ColorTranslator.FromHtml("#EB455F");
            }
        }

        // Starts a new quiz session and closes the result screen
        private void btnTryAgain_Click(object sender, EventArgs e)
        {
            QuizForm quiz = new QuizForm();
            quiz.Show();
            this.Close();
        }

        // Navigates back to the student dashboard and closes the result screen
        private void btnBack_Click(object sender, EventArgs e)
        {
            StudentDashboardForm dashboard = new StudentDashboardForm();
            dashboard.Show();
            this.Close();
        }
    }
}