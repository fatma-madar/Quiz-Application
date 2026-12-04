using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace QuizApplication
{
    public partial class ScoreHistoryForm : Form
    {
        public ScoreHistoryForm()
        {
            InitializeComponent();
        }

        private void pnlActions_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblQuote_Click(object sender, EventArgs e)
        {

        }

        private void lblGreeting_Click(object sender, EventArgs e)
        {

        }

        private void ScoreHistoryForm_Load(object sender, EventArgs e)
        {
            // 1. تطبيق ألوان الجدول (Flat Design)
            dgvScores.BackgroundColor = System.Drawing.ColorTranslator.FromHtml("#D0E8F2");
            dgvScores.EnableHeadersVisualStyles = false; // مهم جداً لتطبيق لون الهيدر المخصص
            dgvScores.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.ColorTranslator.FromHtml("#2B3467");
            dgvScores.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.White;
            dgvScores.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            dgvScores.DefaultCellStyle.Font = new System.Drawing.Font("Segoe UI", 10F);
            dgvScores.DefaultCellStyle.ForeColor = System.Drawing.ColorTranslator.FromHtml("#2B3467");

            // 2. جلب البيانات من قاعدة البيانات
            using (SqlConnection con = Helpers.DBConnection.GetConnection())
            {
                // استعلام يجلب النتائج الخاصة بالطالبة الحالية فقط (باستخدام Session.UserID)
                // نربط جدول Scores بجدول Tests لجلب اسم الاختبار
                string query = @"
        SELECT s.AttemptDate AS [Attempt Date], 
               t.TestName AS [Test Name], 
               s.ScoreValue AS [Score], 
               s.TotalQuestions AS [Total Questions],
               CASE WHEN s.ScoreValue >= (s.TotalQuestions / 2) THEN 'Passed ✅' ELSE 'Failed ❌' END AS [Status]
        FROM Scores s
        INNER JOIN Tests t ON s.TestID = t.TestID
        WHERE s.UserID = @UserID
        ORDER BY s.AttemptDate DESC";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@UserID", Helpers.Session.UserID);

                    try
                    {
                        con.Open();
                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            adapter.Fill(dt); 

                            dgvScores.DataSource = dt; 
                        }

                        // التحقق إذا لم توجد نتائج
                        if (dgvScores.Rows.Count == 0)
                        {
                            lblInfo.Text = "You haven't taken any quizzes yet. Start a new quiz!";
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

        private void btnBack_Click(object sender, EventArgs e)
        {
            // إغلاق هذه الشاشة والعودة للوحة التحكم
            StudentDashboardForm dashboard = new StudentDashboardForm();
            dashboard.Show();
            this.Close();
        }

        private void lblInfo_Click(object sender, EventArgs e)
        {

        }
    }
}
