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
        
        private void LayoutMainPanel()//نوسيط الmain panel
        {
            pnlMain.Left = (this.ClientSize.Width - pnlMain.Width) / 2;
            pnlMain.Top = pnlHeader.Bottom + 10;
        }

        private void LoadQuestions() //عرض الاسئلة في الداتا جريد فيو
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

        private int selectedQuestionID = -1;//عدم تحديد اي سؤال عن فتح الشاشة

        private void ClearFields()//تصفية الحقول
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

            this.Resize += delegate
            {
                LayoutMainPanel();
            };
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void AdminDashboard_Load(object sender, EventArgs e)
        {
            LoadQuestions();
        }

        private void lblDashboard_Click(object sender, EventArgs e)
        {

        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void pnlMain_Paint(object sender, PaintEventArgs e)
        {

        }

        private void txtQuestion_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtOptionA_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtOptionB_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtOptionC_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbCorrectOption_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnAddQues_Click(object sender, EventArgs e)
        {
            // 1. التحقق من الحقول
            if (string.IsNullOrWhiteSpace(txtQuestion.Text) ||
                string.IsNullOrWhiteSpace(txtOptionA.Text) ||
                string.IsNullOrWhiteSpace(txtOptionB.Text) ||
                string.IsNullOrWhiteSpace(txtOptionC.Text) ||
                string.IsNullOrWhiteSpace(txtOptionD.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            // 2. التحقق من اختيار الإجابة الصحيحة
            if (cmbCorrectOption.SelectedIndex == -1)
            {
                MessageBox.Show("Please select the correct answer.");
                return;
            }

            // 3. حفظ السؤال في قاعدة البيانات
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

                // 4. تفريغ الحقول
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

        private void btnClearQues_Click(object sender, EventArgs e)
        {
            selectedQuestionID = -1;
            ClearFields();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            // التأكد من اختيار سؤال
            if (selectedQuestionID == -1)
            {
                MessageBox.Show("Please select a question to update.");
                return;
            }

            // التأكد من تعبئة جميع الحقول
            if (string.IsNullOrWhiteSpace(txtQuestion.Text) ||
                string.IsNullOrWhiteSpace(txtOptionA.Text) ||
                string.IsNullOrWhiteSpace(txtOptionB.Text) ||
                string.IsNullOrWhiteSpace(txtOptionC.Text) ||
                string.IsNullOrWhiteSpace(txtOptionD.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            // التأكد من اختيار الإجابة الصحيحة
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

                // تحديث القائمة
                LoadQuestions();

                // إلغاء تحديد السؤال وتفريغ الحقول
                selectedQuestionID = -1;
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating question: " + ex.Message);
            }

        }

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

        private void dgvQuestions_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // التأكد أن الضغط كان على صف وليس على عنوان الأعمدة
            if (e.RowIndex < 0)
                return;

            DataGridViewRow row = dgvQuestions.Rows[e.RowIndex];

            // حفظ رقم السؤال المحدد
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

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
     "Are you sure you want to logout?",
     "Confirm Logout",
     MessageBoxButtons.YesNo,
     MessageBoxIcon.Question
 );

            if (result == DialogResult.Yes)
            {
                this.Close();
            }
        }
    }
}
