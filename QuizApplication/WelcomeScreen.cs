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
    public partial class WelcomeScreen : Form
    {
        public WelcomeScreen()
        {
            InitializeComponent();
            FormHelper.KeepCentered(this, WellcomScreenPanel);

        }

        private void OpenLoginForm(string role)
        {
            LoginForm loginForm = new LoginForm(role);

            loginForm.FormClosed += (s, args) => this.Show();

            this.Hide();
            loginForm.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
           
        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void welcome_Click(object sender, EventArgs e)
        {

        }


        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void WelcomeScreen_Resize(object sender, EventArgs e)
        {
            
        }

        private void WelcomeScreenPanel_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnStudentContinue_Click(object sender, EventArgs e)
        {
            OpenLoginForm("Student");

        }

        private void btnAdminContinue_Click(object sender, EventArgs e)
        {
            OpenLoginForm("Admin");

        }
    }
}
