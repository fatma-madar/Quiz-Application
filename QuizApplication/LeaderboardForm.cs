using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace QuizApplication
{
    public partial class LeaderboardForm : Form
    {
        public LeaderboardForm()
        {
            InitializeComponent();
        }

        // Loads and displays the top 10 student scores on the leaderboard
        private void LeaderboardForm_Load(object sender, EventArgs e)
        {
            // Apply custom styling to the DataGridView headers and cells
            dgvLeaderboard.BackgroundColor = ColorTranslator.FromHtml("#D0E8F2");
            dgvLeaderboard.EnableHeadersVisualStyles = false;
            dgvLeaderboard.ColumnHeadersDefaultCellStyle.BackColor = ColorTranslator.FromHtml("#2B3467");
            dgvLeaderboard.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvLeaderboard.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvLeaderboard.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvLeaderboard.DefaultCellStyle.ForeColor = ColorTranslator.FromHtml("#2B3467");

            using (SqlConnection con = DBConnection.GetConnection())
            {
                // Query to fetch the top 10 highest scores along with student details and calculated percentage
                string query = @"
                    SELECT TOP 10
                        ROW_NUMBER() OVER (ORDER BY s.Score DESC) AS [Rank],
                        u.FullName AS [Student Name],
                        s.Score AS [Score],
                        s.TotalQuestions AS [Total],
                        CAST(ROUND((s.Score * 100.0 / s.TotalQuestions), 0) AS INT) AS [Percentage],
                        s.AttemptDate AS [Date]
                    FROM Scores s
                    INNER JOIN Users u ON s.UserID = u.UserID
                    ORDER BY s.Score DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    try
                    {
                        con.Open();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            dgvLeaderboard.DataSource = dt;
                        }

                        // Toggle visibility between the DataGridView and the info label based on data presence
                        if (dgvLeaderboard.Rows.Count > 0)
                        {
                            lblInfo.Visible = false;
                            dgvLeaderboard.Visible = true;

                            // Resize and anchor the DataGridView to fill the available panel space
                            dgvLeaderboard.Anchor = AnchorStyles.Top | AnchorStyles.Bottom |
                                                    AnchorStyles.Left | AnchorStyles.Right;
                            dgvLeaderboard.Size = new Size(
                                pnlActions.ClientSize.Width - 20,
                                pnlActions.ClientSize.Height - 20
                            );
                            dgvLeaderboard.Location = new Point(10, 10);
                        }
                        else
                        {
                            lblInfo.Visible = true;
                            dgvLeaderboard.Visible = false;
                            lblInfo.Text = "No quiz attempts recorded yet. Be the first to take a quiz!";
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error loading leaderboard: " + ex.Message, "Error",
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

        private void pnlHeader_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}