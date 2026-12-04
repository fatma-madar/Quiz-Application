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
        public LoginForm(string role)
        {
            InitializeComponent();

            selectedRole = role;

            FormHelper.KeepCentered(this, LoginPanel);

            bool isStudent = (selectedRole == "Student");

            lblRegister.Visible = isStudent;
            lnkRegister.Visible = isStudent;

        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void LoginPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lnkRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();

            registerForm.FormClosed += (s, args) => this.Show();

            this.Hide();
            registerForm.Show();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPass.Text;

            // Check empty fields
            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter your username and password.");
                return;
            }

            try
            {
                string storedHash;
                string accountRole;

                using (SqlConnection con = DBConnection.GetConnection())
                {
                    con.Open();

                    string query = @"
                SELECT PasswordHash, Role
                FROM Users
                WHERE Username = @Username";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.Add("@Username",
                            SqlDbType.NVarChar, 50).Value = username;

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (!reader.Read())
                            {
                                MessageBox.Show("Invalid username or password.");
                                return;
                            }

                            storedHash = reader["PasswordHash"].ToString();
                            accountRole = reader["Role"].ToString();
                        }
                    }
                }

                // Verify password
                if (!PasswordHelper.VerifyPassword(password, storedHash))
                {
                    MessageBox.Show("Invalid username or password.");
                    return;
                }

                // Verify selected portal
                if (!string.Equals(accountRole, selectedRole,
                    StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show("This account does not belong to the selected portal.");
                    return;
                }

                if (selectedRole == "Admin")
                {
                    AdminDashboard admin = new AdminDashboard();

                    admin.FormClosed += (s, args) =>
                    {
                        this.Show();
                        txtUsername.Clear();
                        txtPass.Clear();
                    };

                    admin.Show();
                    this.Hide();
                }
                else if (selectedRole == "Student")
                {
                    // Student Dashboard will be connected here later
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Login error: " + ex.Message);
            }
        }
    }
}
