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
        private int timeRemainingSeconds = 120;
        private int timeTakenSeconds = 0;
        private int score = 0;
        private Dictionary<int, string> studentAnswers = new Dictionary<int, string>();

        public QuizForm()
        {
            InitializeComponent();
        }

        // Loads the form and initializes the timer and first question
        private void QuizForm_Load(object sender, EventArgs e)
        {
            LoadQuestions();
            ShowQuestion();

            quizTimer.Interval = 1000;
            quizTimer.Tick += quizTimer_Tick;
            quizTimer.Start();

            UpdateTimerDisplay();
        }

        // Fetches 5 random questions from the database
        private void LoadQuestions()
        {
            using (SqlConnection con = Helpers.DBConnection.GetConnection())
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

        // Displays the current question and its options on the UI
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

                rdoOption1.Checked = false;
                rdoOption2.Checked = false;
                rdoOption3.Checked = false;
                rdoOption4.Checked = false;

                lblProgress.Text = $"Question {currentQuestionIndex + 1} of {totalQuestions}";
            }
        }

        // Saves the student's selected answer as a letter (A/B/C/D)
        private void SaveStudentAnswer()
        {
            if (currentQuestionIndex >= totalQuestions) return; // <-- أضيفي هذا السطر فقط

            string selectedOption = "";

            if (rdoOption1.Checked) selectedOption = "A";
            else if (rdoOption2.Checked) selectedOption = "B";
            else if (rdoOption3.Checked) selectedOption = "C";
            else if (rdoOption4.Checked) selectedOption = "D";

            int questionID = Convert.ToInt32(quizQuestions.Rows[currentQuestionIndex]["QuestionID"]);

            if (studentAnswers.ContainsKey(questionID))
            {
                studentAnswers[questionID] = selectedOption;
            }
            else
            {
                studentAnswers.Add(questionID, selectedOption);
            }
        }

        // Moves to the next question or disables the Next button at the end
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

        // Handles the timer tick event every second
        private void quizTimer_Tick(object sender, EventArgs e)
        {
            timeTakenSeconds++;
            timeRemainingSeconds--;
            UpdateTimerDisplay();

            if (timeRemainingSeconds <= 0)
            {
                quizTimer.Stop();
                MessageBox.Show("Time is up! The quiz will be submitted automatically.", "Time's Up",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                FinishQuiz();
            }
        }

        // Updates the timer label and changes color when less than a minute remains
        private void UpdateTimerDisplay()
        {
            int minutes = timeRemainingSeconds / 60;
            int seconds = timeRemainingSeconds % 60;
            lblTimer.Text = $"⏱️ {minutes:D2}:{seconds:D2}";

            if (timeRemainingSeconds < 60)
            {
                lblTimer.ForeColor = System.Drawing.Color.Red;
            }
        }

        // Confirms with the user before finishing the quiz manually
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

        // Calculates score, saves it to the database, and opens the ResultForm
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
                    if (!string.IsNullOrEmpty(selectedOption) && selectedOption == correctOption)
                    {
                        score++;
                    }
                }
            }

            try
            {
                using (SqlConnection con = Helpers.DBConnection.GetConnection())
                {
                    string insertQuery = "INSERT INTO Scores (UserID, Score, TotalQuestions, AttemptDate) VALUES (@UserID, @Score, @Total, @Date)";
                    using (SqlCommand cmd = new SqlCommand(insertQuery, con))
                    {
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

            ResultForm resultForm = new ResultForm();
            resultForm.Score = score;
            resultForm.TotalQuestions = totalQuestions;
            resultForm.TimeTakenSeconds = timeTakenSeconds;
            resultForm.Show();

            this.Close();
        }

        // Returns to the student dashboard
        private void btnBack_Click(object sender, EventArgs e)
        {
            quizTimer.Stop();
            StudentDashboardForm dashboard = new StudentDashboardForm();
            dashboard.Show();
            this.Close();
        }
    }
}