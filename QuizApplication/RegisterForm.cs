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
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {
            FormHelper.KeepCentered(this, registerPanel);

        }

        private void lnkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPass.Text;
            string confirmPassword = txtConfirmPass.Text;

            // 1. Check empty fields
            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            // 2. Check password confirmation
            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match!");
                txtConfirmPass.Clear();
                txtConfirmPass.Focus();
                return;
            }

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    // 3. Check if username already exists
                    string checkQuery =
                        "SELECT COUNT(*) FROM Users WHERE Username = @Username";

                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;

                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (count > 0)
                        {
                            MessageBox.Show("This username is already taken!");
                            txtUsername.Focus();
                            return;
                        }
                    }

                    // 4. Hash the password
                    string hashedPassword = PasswordHelper.HashPassword(password);

                    // 5. Insert new student
                    string insertQuery = @"
                INSERT INTO Users (FullName, Username, PasswordHash, Role)
                VALUES (@FullName, @Username, @PasswordHash, @Role)";

                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, con))
                    {
                        insertCmd.Parameters.Add("@FullName", SqlDbType.NVarChar, 100).Value = fullName;
                        insertCmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;
                        insertCmd.Parameters.Add("@PasswordHash", SqlDbType.NVarChar, 255).Value = hashedPassword;
                        insertCmd.Parameters.Add("@Role", SqlDbType.NVarChar, 20).Value = "Student";

                        int result = insertCmd.ExecuteNonQuery();

                        if (result == 1)
                        {
                            MessageBox.Show("Registration successful! Please log in.");
                            this.Close();
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                {
                    MessageBox.Show("This username is already taken!");
                }
                else
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Registration failed: " + ex.Message);
            }
        }


    }
}
