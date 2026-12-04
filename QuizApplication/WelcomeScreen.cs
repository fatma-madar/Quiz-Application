using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuizApplication
{
    // Entry point of the application allowing users to choose between student and admin portals
    public partial class WelcomeScreen : Form
    {
        // Initializes the welcome screen and centers its main panel on the form
        public WelcomeScreen()
        {
            InitializeComponent();
            FormHelper.KeepCentered(this, WellcomScreenPanel);

        }

        // Opens the login form for the specified role and returns to this screen when closed
        private void OpenLoginForm(string role)
        {
            LoginForm loginForm = new LoginForm();

            // Re-show the welcome screen when the login form is closed
            loginForm.FormClosed += (s, args) => this.Show();

            this.Hide();
            loginForm.Show();
        }

        // Opens the login form configured for the student portal
        private void btnStudentContinue_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm("Student");
            loginForm.Show();
            this.Hide();
        }

        // Opens the login form configured for the admin portal
        private void btnAdminContinue_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm("Admin");
            loginForm.Show();
            this.Hide();
        }
    }
}