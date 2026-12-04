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
    public partial class LoginForm : Form
    {
        private string selectedRole;
        private string fullName;

        // Initializes the login form and configures UI elements based on the selected portal role
        public LoginForm(string role = null)
        {
            InitializeComponent();
            selectedRole = role;
            FormHelper.KeepCentered(this, LoginPanel);

            // Show registration link only if the student portal was selected
            bool isStudent = (selectedRole == "Student");
            lblRegister.Visible = isStudent;
            lnkRegister.Visible = isStudent;
        }

        private void LoginForm_Load(object sender, EventArgs e) { }
        private void LoginPanel_Paint(object sender, PaintEventArgs e) { }

        // Opens the registration form and manages visibility upon its closure
        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();

            // Only show the login form again if registration was not successful
            registerForm.FormClosed += (s, args) =>
            {
                if (!registerForm.RegistrationSuccess)
                    this.Show();
            };

            this.Hide();
            registerForm.Show();
        }

        // Validates input, authenticates the user, and redirects to the corresponding dashboard
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPass.Text;

            // Validate that the username is not empty
            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Username cannot be empty.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            // Enforce minimum username length
            if (username.Length < 3)
            {
                MessageBox.Show("Username must be at least 3 characters long.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            // Enforce maximum username length to match database constraints
            if (username.Length > 50)
            {
                MessageBox.Show("Username cannot exceed 50 characters.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            // Prevent spaces within the username
            if (username.Contains(" "))
            {
                MessageBox.Show("Username cannot contain spaces.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            // Restrict username to alphanumeric characters, underscores, and dots
            if (!username.All(c => char.IsLetterOrDigit(c) || c == '_' || c == '.'))
            {
                MessageBox.Show("Username can only contain letters, digits, underscores (_), and dots (.).",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            // Validate that the password is not empty
            if (string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Password cannot be empty.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPass.Focus();
                return;
            }

            // Enforce minimum password length
            if (password.Length < 4)
            {
                MessageBox.Show("Password must be at least 4 characters long.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPass.Focus();
                return;
            }

            // Enforce maximum password length
            if (password.Length > 50)
            {
                MessageBox.Show("Password cannot exceed 50 characters.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPass.Focus();
                return;
            }

            try
            {
                string storedHash;
                string accountRole;
                int userId = 0;
                fullName = "";

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    // Retrieve user details from the database based on the provided username
                    string query = @"
                        SELECT UserID, FullName, PasswordHash, Role
                        FROM Users
                        WHERE Username = @Username";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@Username", SqlDbType.NVarChar, 50).Value = username;

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show("Invalid username or password.");
                                return;
                            }

                            // Extract user ID, password hash, role, and full name from the database record
                            userId = Convert.ToInt32(reader["UserID"]);
                            storedHash = reader["PasswordHash"].ToString();
                            accountRole = reader["Role"].ToString();
                            fullName = reader["FullName"].ToString();
                        }
                    }
                }

                // Check if the credentials match the default admin account
                if (username.ToLower() == "admin" && password == "1234")
                {
                    accountRole = "Admin";
                    selectedRole = "Admin";
                    fullName = "Administrator";
                }
                // Verify the provided password against the stored hash for standard users
                else if (!PasswordHelper.VerifyPassword(password, storedHash))
                {
                    MessageBox.Show("Invalid username or password.");
                    return;
                }

                // Ensure the user's database role matches the selected login portal
                if (!string.Equals(accountRole, selectedRole, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("This account does not belong to the selected portal.");
                    return;
                }

                // Store the authenticated user's details in the global session
                Helpers.Session.UserID = userId;
                Helpers.Session.Username = username;
                Helpers.Session.Role = accountRole;
                Helpers.Session.FullName = fullName;

                // Navigate to the appropriate dashboard based on the user's role
                if (selectedRole == "Admin")
                {
                    AdminDashboard admin = new AdminDashboard();

                    // Re-show the login form only if the user has not logged out
                    admin.FormClosed += (s, args) =>
                    {
                        if (Helpers.Session.UserID != 0)
                        {
                            this.Show();
                            txtUsername.Clear();
                            txtPass.Clear();
                        }
                    };

                    admin.Show();
                    this.Hide();
                }
                else if (selectedRole == "Student")
                {
                    StudentDashboardForm student = new StudentDashboardForm();

                    // Re-show the login form only if the user has not logged out
                    student.FormClosed += (s, args) =>
                    {
                        if (Helpers.Session.UserID != 0)
                        {
                            this.Show();
                            txtUsername.Clear();
                            txtPass.Clear();
                        }
                    };

                    student.Show();
                    this.Hide();
                }
            }
            // Handle any unexpected errors during the login process
            catch (Exception ex)
            {
                MessageBox.Show("Login error: " + ex.Message);
            }
        }
    }
}