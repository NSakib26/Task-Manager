using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Configuration;

namespace TaskManager
{
    public partial class SignUp : Form
    {
        public SignUp()
        {
            InitializeComponent();
            //MessageBox.Show("FORM LOADED");

        }

        private void signupTitle_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void loginLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            introForm introForm = new introForm();
            introForm.Show();
            Hide();
            //this.Close();
        }

        private void SignUp_Load(object sender, EventArgs e)
        {

        }

        private void nameFiled_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtUserName_Leave(object sender, EventArgs e)
        {
            if (txtUserName.Text == "")
            {
                MessageBox.Show("User Name is required");
                txtUserName.Focus();
            }
        }

        private void txtEmail_Leave(object sender, EventArgs e)
        {
            if (!txtEmail.Text.Contains("@"))
            {
                MessageBox.Show("Invalid Email Address");
                txtEmail.Focus();
            }
        }

        private void txtPassword_Leave(object sender, EventArgs e)
        {
            if (txtPassword.Text.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters");
                txtPassword.Focus();
            }
        }

        private void txtRePassword_Leave(object sender, EventArgs e)
        {
            if (txtPassword.Text != txtRePassword.Text)
            {
                MessageBox.Show("Passwords do not match");
                txtRePassword.Focus();
            }
        }

        private void btnSignUp_Leave(object sender, EventArgs e)
        {

        }

        private void loginLink_Leave(object sender, EventArgs e)
        {

        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            
            string gender = "";

            if (rbMale.Checked)
                gender = "Male";
            else if (rbFemale.Checked)
                gender = "Female";
            else
            {
                MessageBox.Show("Please select gender");
                return;
            }

            if (txtUserName.Text == "" || txtEmail.Text == "" ||
                txtPassword.Text == "" || txtRePassword.Text == "")
            {
                MessageBox.Show("All fields are required");
                return;
            }

            if (txtPassword.Text != txtRePassword.Text)
            {
                MessageBox.Show("Passwords do not match");
                return;
            }
            else {
                string cs = ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;
               
                SqlConnection con = new SqlConnection(cs);
                string query = "INSERT INTO Users (UserName, Email, Gender, Password) " +
                               "VALUES (@username, @email, @gender, @password)";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@username", txtUserName.Text);
                cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@gender", gender);
                cmd.Parameters.AddWithValue("@password", txtPassword.Text);
                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Sign Up Successful");
                this.Close();
                //introForm lg = new introForm();
                //lg.Show();
                ////this.Hide();


            }

        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void loginLink_DoubleClick(object sender, EventArgs e)
        {

        }

        private void loginLink_Click(object sender, EventArgs e)
        {
            introForm lg = new introForm();

            lg.Show();
        }
    }
}
