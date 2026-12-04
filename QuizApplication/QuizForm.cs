using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuizApplication
{
    public partial class QuizForm : Form
    {
        private DataTable quizQuestions;
        private int currentQuestionIndex = 0;
        private int totalQuestions = 0;
        private int timeRemainingSeconds = 60;
        private int timeTakenSeconds = 0;
        private int score = 0;
        private Dictionary<int, string> studentAnswers = new Dictionary<int, string>();

        public QuizForm()
        {
            InitializeComponent();
        }

        // Initializes the quiz form, loads questions, and starts the countdown timer
        private void QuizForm_Load(object sender, EventArgs e)
        {
            LoadQuestions();
            ShowQuestion();

            // Configure the timer to tick every second
            quizTimer.Interval = 1000;
            quizTimer.Tick += quizTimer_Tick;
            quizTimer.Start();

            UpdateTimerDisplay();
        }

        // Fetches 5 random questions from the database and populates the DataTable
        private void LoadQuestions()
        {
            using (SqlConnection con = DBConnection.GetConnection())
            {
                string query = "SELECT TOP 5 QuestionID, QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectOption FROM Questions ORDER BY NEWID()";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    try
                    {
                        con.Open();
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        quizQuestions = new DataTable();
                        adapter.Fill(quizQuestions);

                        totalQuestions = quizQuestions.Rows.Count;

                        // Close the form if no questions are available in the database
                        if (totalQuestions == 0)
                        {
                            MessageBox.Show("No questions found in the database!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            this.Close();
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error loading questions: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // Displays the text and options for the current question on the UI
        private void ShowQuestion()
        {
            if (currentQuestionIndex < totalQuestions)
            {
                DataRow row = quizQuestions.Rows[currentQuestionIndex];

                lblQuestionText.Text = row["QuestionText"].ToString();

                rdoOption1.Text = row["OptionA"].ToString();
                rdoOption2.Text = row["OptionB"].ToString();
                rdoOption3.Text = row["OptionC"].ToString();
                rdoOption4.Text = row["OptionD"].ToString();

                // Reset all radio buttons to unchecked for the new question
                rdoOption1.Checked = false;
                rdoOption2.Checked = false;
                rdoOption3.Checked = false;
                rdoOption4.Checked = false;

                lblProgress.Text = $"Question {currentQuestionIndex + 1} of {totalQuestions}";
            }
        }

        // Records the student's selected answer for the current question in the dictionary
        private void SaveStudentAnswer()
        {
            if (currentQuestionIndex >= totalQuestions) return;

            string selectedOption = "";

            // Map the selected radio button to its corresponding option letter
            if (rdoOption1.Checked) selectedOption = "A";
            else if (rdoOption2.Checked) selectedOption = "B";
            else if (rdoOption3.Checked) selectedOption = "C";
            else if (rdoOption4.Checked) selectedOption = "D";

            int questionID = Convert.ToInt32(quizQuestions.Rows[currentQuestionIndex]["QuestionID"]);

            // Update the answer if it already exists, otherwise add it to the dictionary
            if (studentAnswers.ContainsKey(questionID))
            {
                studentAnswers[questionID] = selectedOption;
            }
            else
            {
                studentAnswers.Add(questionID, selectedOption);
            }
        }

        // Advances to the next question or disables the button when the last question is reached
        private void btnNext_Click(object sender, EventArgs e)
        {
            SaveStudentAnswer();

            currentQuestionIndex++;

            if (currentQuestionIndex < totalQuestions)
            {
                ShowQuestion();
            }
            else
            {
                btnNext.Enabled = false;
                MessageBox.Show("You have reached the last question. Click Finish to submit.", "End of Quiz", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Decrements the remaining time, updates the display, and auto-submits when time runs out
        private void quizTimer_Tick(object sender, EventArgs e)
        {
            timeTakenSeconds++;
            timeRemainingSeconds--;
            UpdateTimerDisplay();

            // Warn the user when 30 seconds remain
            if (timeRemainingSeconds == 30)
            {
                MessageBox.Show("Only 30 seconds remaining!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // Warn the user when 10 seconds remain
            if (timeRemainingSeconds == 10)
            {
                MessageBox.Show("Only 10 seconds left! Hurry up!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // Stop the timer and submit the quiz automatically when time reaches zero
            if (timeRemainingSeconds <= 0)
            {
                quizTimer.Stop();
                MessageBox.Show("Time is up! The quiz will be submitted automatically.", "Time's Up",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                FinishQuiz();
            }
        }

        // Updates the timer label text and changes its color based on the remaining time
        private void UpdateTimerDisplay()
        {
            int minutes = timeRemainingSeconds / 60;
            int seconds = timeRemainingSeconds % 60;
            lblTimer.Text = $" {minutes:D2}:{seconds:D2}";

            // Change timer color to red and bold when less than 30 seconds remain
            if (timeRemainingSeconds < 30)
            {
                lblTimer.ForeColor = Color.Red;
                lblTimer.Font = new Font(lblTimer.Font, FontStyle.Bold);
            }
            // Change timer color to orange when less than 45 seconds remain
            else if (timeRemainingSeconds < 45)
            {
                lblTimer.ForeColor = Color.Orange;
                lblTimer.Font = new Font(lblTimer.Font, FontStyle.Regular);
            }
            // Default white color for normal time remaining
            else
            {
                lblTimer.ForeColor = Color.White;
                lblTimer.Font = new Font(lblTimer.Font, FontStyle.Regular);
            }
        }

        // Prompts the user for confirmation before manually submitting the quiz
        private void btnFinish_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to finish the quiz?",
                "Confirm Finish", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                quizTimer.Stop();
                FinishQuiz();
            }
        }

        // Calculates the final score, saves it to the database, and displays the result form
        private void FinishQuiz()
        {
            SaveStudentAnswer();

            score = 0;
            foreach (var answer in studentAnswers)
            {
                int questionID = answer.Key;
                string selectedOption = answer.Value;

                DataRow[] questionRow = quizQuestions.Select($"QuestionID = {questionID}");
                if (questionRow.Length > 0)
                {
                    string correctOption = questionRow[0]["CorrectOption"].ToString().Trim();
                    // Increment score only if the selected option matches the correct option
                    if (!string.IsNullOrEmpty(selectedOption) && selectedOption == correctOption)
                    {
                        score++;
                    }
                }
            }

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string insertQuery = "INSERT INTO Scores (UserID, Score, TotalQuestions, AttemptDate) VALUES (@UserID, @Score, @Total, @Date)";
                    using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                    {
                        // Use the current user's ID from the session to link the score
                        cmd.Parameters.AddWithValue("@UserID", Helpers.Session.UserID);
                        cmd.Parameters.AddWithValue("@Score", score);
                        cmd.Parameters.AddWithValue("@Total", totalQuestions);
                        cmd.Parameters.AddWithValue("@Date", DateTime.Now);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving score: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Pass the calculated statistics to the result form and display it
            ResultForm resultForm = new ResultForm();
            resultForm.Score = score;
            resultForm.TotalQuestions = totalQuestions;
            resultForm.TimeTakenSeconds = timeTakenSeconds;
            resultForm.Show();

            this.Close();
        }

        // Stops the timer and returns the user to the student dashboard without saving the score
        private void btnBack_Click(object sender, EventArgs e)
        {
            quizTimer.Stop();
            StudentDashboardForm dashboard = new StudentDashboardForm();
            dashboard.Show();
            this.Close();
        }

    }
}