using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace QuizApplication
{
    public partial class ResultForm : Form
    {
        public int Score { get; set; }
        public int TotalQuestions { get; set; }
        public int TimeTakenSeconds { get; set; }

        public ResultForm()
        {
            InitializeComponent();
        }

        // Loads the result form, displays score, updates UI based on pass/fail
        private void ResultForm_Load(object sender, EventArgs e)
        {
            int percentage = TotalQuestions > 0 ? (Score * 100 / TotalQuestions) : 0;
            bool passed = percentage >= 50;

            lblScore.Text = $"Score: {Score}/{TotalQuestions}";
            progressBarScore.Value = percentage;

            int minutes = TimeTakenSeconds / 60;
            int seconds = TimeTakenSeconds % 60;
            lblTime.Text = $"Time: {minutes:D2}:{seconds:D2}";
            lblDate.Text = $"Date: {DateTime.Now:MMM dd, yyyy}";

            if (passed)
            {
                lblCongrats.Text = " Quiz Completed!";
                lblStatus.Text = "Status: Passed ";
                lblStatus.ForeColor = ColorTranslator.FromHtml("#2E7D32");
            }
            else
            {
                lblCongrats.Text = "Better luck next time!";
                lblStatus.Text = "Status: Failed ";
                lblStatus.ForeColor = ColorTranslator.FromHtml("#EB455F");
            }
        }

        // Opens a new quiz session and closes this form
        private void btnTryAgain_Click(object sender, EventArgs e)
        {
            QuizForm quiz = new QuizForm();
            quiz.Show();
            this.Close();
        }

        // Returns to the student dashboard
        private void btnBack_Click(object sender, EventArgs e)
        {
            StudentDashboardForm dashboard = new StudentDashboardForm();
            dashboard.Show();
            this.Close();
        }
    }
}