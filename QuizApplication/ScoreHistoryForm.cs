using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace QuizApplication
{
    // Displays the logged-in student's past quiz attempts and their results
    public partial class ScoreHistoryForm : Form
    {
        // Initializes the score history form components
        public ScoreHistoryForm()
        {
            InitializeComponent();
        }

        // Loads the student's score history from the database and formats the DataGridView
        private void ScoreHistoryForm_Load(object sender, EventArgs e)
        {
            // Apply custom styling to the DataGridView headers and cells
            dgvScores.BackgroundColor = ColorTranslator.FromHtml("#D0E8F2");
            dgvScores.EnableHeadersVisualStyles = false;
            dgvScores.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#2B3467");
            dgvScores.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvScores.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvScores.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvScores.DefaultCellStyle.ForeColor = ColorTranslator.FromHtml("#2B3467");

            // Disable adding or deleting rows and set the grid to read-only mode
            dgvScores.AllowUserToAddRows = false;
            dgvScores.AllowUserToDeleteRows = false;
            dgvScores.ReadOnly = true;
            dgvScores.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvScores.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvScores.MultiSelect = false;

            using (SqlConnection con = DBConnection.GetConnection())
            {
                // Query to retrieve past quiz attempts for the current user
                string query = @"
                    SELECT AttemptDate AS [Date], 
                           Score AS [Score], 
                           TotalQuestions AS [Total],
                           CASE WHEN Score >= (TotalQuestions / 2) THEN 'PASSED' ELSE 'FAILED' END AS [Status]
                    FROM Scores
                    WHERE UserID = @UserID
                    ORDER BY AttemptDate DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    // Pass the current user's ID to the query parameter
                    cmd.Parameters.AddWithValue("@UserID", Helpers.Session.UserID);

                    try
                    {
                        con.Open();
                        DataTable dt = new DataTable();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            // Fill the DataTable with the query results and bind it to the grid
                            adapter.Fill(dt);
                        }

                        dgvScores.DataSource = dt;

                        // Apply color coding to the status column based on pass or fail result
                        foreach (DataGridViewRow row in dgvScores.Rows)
                        {
                            string status = row.Cells["Status"].Value?.ToString();
                            if (status == "PASSED")
                                row.Cells["Status"].Style.ForeColor = ColorTranslator.FromHtml("#2E7D32");
                            else
                                row.Cells["Status"].Style.ForeColor = ColorTranslator.FromHtml("#EB455F");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error loading scores: " + ex.Message, "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        // Navigates back to the student dashboard and closes the current form
        private void btnBack_Click(object sender, EventArgs e)
        {
            StudentDashboardForm dashboard = new StudentDashboardForm();
            dashboard.Show();
            this.Close();
        }
    }
}