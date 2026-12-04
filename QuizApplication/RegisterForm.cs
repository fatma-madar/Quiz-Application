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
    // Handles the user registration process and validates input fields
    public partial class RegisterForm : Form
    {
        // Indicates whether the registration was successful to manage form navigation
        public bool RegistrationSuccess { get; set; } = false;

        // Initializes the registration form components
        public RegisterForm()
        {
            InitializeComponent();
        }

        // Centers the registration form on the screen when loaded
        private void RegisterForm_Load(object sender, EventArgs e)
        {
            FormHelper.KeepCentered(this, registerPanel);
        }

        // Closes the registration form to return to the login screen
        private void lnkLogin_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Close();
        }

        // Validates user input and creates a new student account in the database
        private void btnRegister_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPass.Text;
            string confirmPassword = txtConfirmPass.Text;

            // Validate that the full name is not empty
            if (string.IsNullOrWhiteSpace(fullName))
            {
                MessageBox.Show("Full name cannot be empty.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return;
            }

            // Validate that the username is not empty
            if (string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Username cannot be empty.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

            // Validate that the password confirmation is not empty
            if (string.IsNullOrWhiteSpace(confirmPassword))
            {
                MessageBox.Show("Please confirm your password.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmPass.Focus();
                return;
            }

            // Enforce minimum length for the full name
            if (fullName.Length < 2)
            {
                MessageBox.Show("Full name must be at least 2 characters long.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return;
            }

            // Enforce maximum length for the full name to match database constraints
            if (fullName.Length > 100)
            {
                MessageBox.Show("Full name cannot exceed 100 characters.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return;
            }

            // Restrict full name to letters, spaces, hyphens, and apostrophes
            if (!fullName.All(c => char.IsLetter(c) || char.IsWhiteSpace(c) || c == '-' || c == '\''))
            {
                MessageBox.Show("Full name can only contain letters, spaces, hyphens (-), and apostrophes (').",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return;
            }

            // Enforce minimum length for the username
            if (username.Length < 3)
            {
                MessageBox.Show("Username must be at least 3 characters long.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            // Enforce maximum length for the username to match database constraints
            if (username.Length > 50)
            {
                MessageBox.Show("Username cannot exceed 50 characters.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtUsername.Focus();
                return;
            }

            // Prevent spaces in the username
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

            // Enforce minimum length for the password
            if (password.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters long.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPass.Focus();
                return;
            }

            // Enforce maximum length for the password
            if (password.Length > 50)
            {
                MessageBox.Show("Password cannot exceed 50 characters.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPass.Focus();
                return;
            }

            // Ensure the password contains at least one letter and one digit for security
            bool hasLetter = password.Any(char.IsLetter);
            bool hasDigit = password.Any(char.IsDigit);

            if (!hasLetter || !hasDigit)
            {
                MessageBox.Show("Password must contain at least one letter and one digit.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPass.Focus();
                return;
            }

            // Verify that the password and confirmation password match exactly
            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match!", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtConfirmPass.Clear();
                txtConfirmPass.Focus();
                return;
            }

            try
            {
                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    // Check if the username is already registered in the database
                    string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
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

                    // Hash the password securely before storing it
                    string hashedPassword = PasswordHelper.HashPassword(password);

                    // Insert the new student record into the Users table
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
                            // Retrieve the auto-generated UserID for the newly created account
                            int newUserId;
                            using (SqlCommand idCmd = new SqlCommand("SELECT SCOPE_IDENTITY()", con))
                            {
                                object idResult = idCmd.ExecuteScalar();
                                // Fallback query to fetch UserID if SCOPE_IDENTITY returns null
                                if (idResult == null || idResult == DBNull.Value)
                                {
                                    using (SqlCommand fetchCmd = new SqlCommand(
                                        "SELECT UserID FROM Users WHERE Username = @U", con))
                                    {
                                        fetchCmd.Parameters.Add("@U", SqlDbType.NVarChar, 50).Value = username;
                                        newUserId = Convert.ToInt32(fetchCmd.ExecuteScalar());
                                    }
                                }
                                else
                                {
                                    newUserId = Convert.ToInt32(idResult);
                                }
                            }

                            // Store the new user details in the global session
                            Helpers.Session.UserID = newUserId;
                            Helpers.Session.Username = username;
                            Helpers.Session.FullName = fullName;
                            Helpers.Session.Role = "Student";

                            // Mark registration as successful to prevent the login form from reappearing
                            RegistrationSuccess = true;
                            MessageBox.Show("Registration successful! Welcome to Quiz App", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Open the student dashboard and close the registration form
                            StudentDashboardForm student = new StudentDashboardForm();
                            student.Show();
                            this.Close();
                        }
                    }
                }
            }
            // Handle specific SQL exceptions for duplicate username entries
            catch (SqlException ex)
            {
                if (ex.Number == 2601 || ex.Number == 2627)
                    MessageBox.Show("This username is already taken!");
                else
                    MessageBox.Show("Database error: " + ex.Message);
            }
            // Handle general exceptions during the registration process
            catch (Exception ex)
            {
                MessageBox.Show("Registration failed: " + ex.Message);
            }
        }
    }
}