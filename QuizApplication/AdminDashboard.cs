using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace QuizApplication
{
    public partial class AdminDashboard : Form
    {

        // Centers the main panel horizontally and positions it below the header
        private void LayoutMainPanel()
        {
            pnlMain.Left = (this.ClientSize.Width - pnlMain.Width) / 2;
            pnlMain.Top = pnlHeader.Bottom + 10;
        }

        // Retrieves all questions from the database and displays them in the DataGridView
        private void LoadQuestions()
        {
            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"SELECT QuestionID, QuestionText, CorrectOption
                             FROM Questions
                             ORDER BY QuestionID DESC";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, con))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                        dgvQuestions.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading questions: " + ex.Message);
            }
        }

        // Tracks the currently selected question ID for update or delete operations
        private int selectedQuestionID = -1;

        // Resets all input fields and the correct option dropdown to their default state
        private void ClearFields()
        {
            txtQuestion.Clear();
            txtOptionA.Clear();
            txtOptionB.Clear();
            txtOptionC.Clear();
            txtOptionD.Clear();

            cmbCorrectOption.SelectedIndex = -1;
        }

        public AdminDashboard()
        {
            InitializeComponent();
            LayoutMainPanel();

            // Recalculates the panel position whenever the form is resized
            this.Resize += delegate
            {
                LayoutMainPanel();
            };
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        // Loads the questions list when the dashboard form is first displayed
        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            LoadQuestions();
        }

        // Validates the input fields and inserts a new question into the database
        private void btnAddQues_Click(object sender, EventArgs e)
        {
            // Ensure all question and option text fields are filled
            if (string.IsNullOrWhiteSpace(txtQuestion.Text) ||
                string.IsNullOrWhiteSpace(txtOptionA.Text) ||
                string.IsNullOrWhiteSpace(txtOptionB.Text) ||
                string.IsNullOrWhiteSpace(txtOptionC.Text) ||
                string.IsNullOrWhiteSpace(txtOptionD.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            // Ensure a correct option has been selected from the dropdown
            if (cmbCorrectOption.SelectedIndex == -1)
            {
                MessageBox.Show("Please select the correct answer.");
                return;
            }

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"INSERT INTO Questions
                (QuestionText, OptionA, OptionB, OptionC, OptionD, CorrectOption)
                VALUES
                (@QuestionText, @OptionA, @OptionB, @OptionC, @OptionD, @CorrectOption)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@QuestionText", txtQuestion.Text.Trim());
                        cmd.Parameters.AddWithValue("@OptionA", txtOptionA.Text.Trim());
                        cmd.Parameters.AddWithValue("@OptionB", txtOptionB.Text.Trim());
                        cmd.Parameters.AddWithValue("@OptionC", txtOptionC.Text.Trim());
                        cmd.Parameters.AddWithValue("@OptionD", txtOptionD.Text.Trim());
                        cmd.Parameters.AddWithValue("@CorrectOption", cmbCorrectOption.SelectedItem.ToString());

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Question added successfully!");

                // Clear the input fields for the next entry
                txtQuestion.Clear();
                txtOptionA.Clear();
                txtOptionB.Clear();
                txtOptionC.Clear();
                txtOptionD.Clear();
                cmbCorrectOption.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding question: " + ex.Message);
            }

            LoadQuestions();
        }

        // Resets the selected question ID and clears the input fields
        private void btnClearQues_Click(object sender, EventArgs e)
        {
            selectedQuestionID = -1;
            ClearFields();
        }

        // Validates the input and updates the selected question in the database
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // Ensure a question has been selected from the grid
            if (selectedQuestionID == -1)
            {
                MessageBox.Show("Please select a question to update.");
                return;
            }

            // Ensure all question and option text fields are filled
            if (string.IsNullOrWhiteSpace(txtQuestion.Text) ||
                string.IsNullOrWhiteSpace(txtOptionA.Text) ||
                string.IsNullOrWhiteSpace(txtOptionB.Text) ||
                string.IsNullOrWhiteSpace(txtOptionC.Text) ||
                string.IsNullOrWhiteSpace(txtOptionD.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            // Ensure a correct option has been selected from the dropdown
            if (cmbCorrectOption.SelectedIndex == -1)
            {
                MessageBox.Show("Please select the correct answer.");
                return;
            }

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"UPDATE Questions
                             SET QuestionText = @QuestionText,
                                 OptionA = @OptionA,
                                 OptionB = @OptionB,
                                 OptionC = @OptionC,
                                 OptionD = @OptionD,
                                 CorrectOption = @CorrectOption
                             WHERE QuestionID = @QuestionID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@QuestionText", txtQuestion.Text.Trim());
                        cmd.Parameters.AddWithValue("@OptionA", txtOptionA.Text.Trim());
                        cmd.Parameters.AddWithValue("@OptionB", txtOptionB.Text.Trim());
                        cmd.Parameters.AddWithValue("@OptionC", txtOptionC.Text.Trim());
                        cmd.Parameters.AddWithValue("@OptionD", txtOptionD.Text.Trim());
                        cmd.Parameters.AddWithValue("@CorrectOption",
                            cmbCorrectOption.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@QuestionID", selectedQuestionID);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Question updated successfully!");

                // Refresh the questions list and reset the form
                LoadQuestions();

                selectedQuestionID = -1;
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating question: " + ex.Message);
            }

        }

        // Confirms with the user and deletes the selected question from the database
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedQuestionID == -1)
            {
                MessageBox.Show("Please select a question to delete.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this question?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            // Abort deletion if the user clicks No
            if (result == DialogResult.No)
                return;

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"DELETE FROM Questions
                             WHERE QuestionID = @QuestionID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@QuestionID", selectedQuestionID);

                        con.Open();
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Question deleted successfully!");

                LoadQuestions();

                selectedQuestionID = -1;
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting question: " + ex.Message);
            }

        }

        private void dgvQuestions_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        // Populates the input fields with the details of the selected question from the grid
        private void dgvQuestions_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ignore clicks on the column headers
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvQuestions.Rows[e.RowIndex];

            // Store the ID of the selected question for future operations
            selectedQuestionID = Convert.ToInt32(row.Cells["QuestionID"].Value);

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    string query = @"SELECT * FROM Questions
                             WHERE QuestionID = @QuestionID";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@QuestionID", selectedQuestionID);

                        con.Open();

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtQuestion.Text = reader["QuestionText"].ToString();
                                txtOptionA.Text = reader["OptionA"].ToString();
                                txtOptionB.Text = reader["OptionB"].ToString();
                                txtOptionC.Text = reader["OptionC"].ToString();
                                txtOptionD.Text = reader["OptionD"].ToString();

                                cmbCorrectOption.SelectedItem =
                                    reader["CorrectOption"].ToString();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error selecting question: " + ex.Message);
            }
        }

        // Prompts the user for confirmation before closing the dashboard
        private void btnLogout_Click(object sender, EventArgs e) { 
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
    }
}