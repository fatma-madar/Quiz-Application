using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuizApplication.Helpers; // Important for accessing DBConnection and Session
using System.Data.SqlClient;


namespace QuizApplication
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            // 1. Validation - check if fields are filled
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter username and password.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Database connection and check credentials
            using (SqlConnection con = DBConnection.GetConnection())
            {
                string query = "SELECT UserID, FullName, Role FROM Users WHERE Username = @Username AND PasswordHash = @Password";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@Username", txtUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@Password", txtPassword.Text);

                    try
                    {
                        con.Open();
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read()) // if user found
                            {
                                // 3. Store user data in Session
                                Session.UserID = Convert.ToInt32(reader["UserID"]);
                                Session.FullName = reader["FullName"].ToString();
                                Session.Role = reader["Role"].ToString();
                                Session.Username = txtUsername.Text.Trim();

                                MessageBox.Show($"Welcome, {Session.FullName}!", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);

                                // 4. Route according to role
                                if (Session.Role == "Admin")
                                {
                                    // AdminDashboardForm adminForm = new AdminDashboardForm();
                                    // adminForm.Show();
                                    // this.Hide();
                                    MessageBox.Show("Admin Dashboard will open (under development by Fatima).", "Information");
                                }
                                else
                                {
                                    // StudentDashboardForm studentForm = new StudentDashboardForm();
                                    // studentForm.Show();
                                    // this.Hide();
                                    MessageBox.Show("Student Dashboard will open (under development by Sara).", "Information");
                                }
                            }
                            else
                            {
                                MessageBox.Show("Username or password is incorrect.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        } // End of SqlDataReader using block
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("An error occurred while connecting: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                } // End of SqlCommand using block
            } // End of SqlConnection using block
        }

        private void llblRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            StudentDashboardForm registerForm = new StudentDashboardForm();
            registerForm.ShowDialog();
        }
    }
}
