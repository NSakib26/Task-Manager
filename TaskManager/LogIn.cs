using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TaskManager
{
    public partial class introForm : Form
    {
        private Label label2;
        private Label label3;
        private Label emailTitle;
        private Label passTitle;
        private TextBox emailFiled;
        private TextBox passFiled;
        private CheckBox showPass;
        private Button login;
        private Label label4;
        private LinkLabel signUpLink;

        public introForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.emailTitle = new System.Windows.Forms.Label();
            this.passTitle = new System.Windows.Forms.Label();
            this.emailFiled = new System.Windows.Forms.TextBox();
            this.passFiled = new System.Windows.Forms.TextBox();
            this.showPass = new System.Windows.Forms.CheckBox();
            this.login = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.signUpLink = new System.Windows.Forms.LinkLabel();
            this.SuspendLayout();
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(229, 132);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(0, 16);
            this.label2.TabIndex = 1;
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Lucida Handwriting", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(183, 105);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(454, 27);
            this.label3.TabIndex = 2;
            this.label3.Text = " Plan your tasks, Organize your life";
            // 
            // emailTitle
            // 
            this.emailTitle.AutoSize = true;
            this.emailTitle.BackColor = System.Drawing.Color.Transparent;
            this.emailTitle.Font = new System.Drawing.Font("Arial Rounded MT Bold", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.emailTitle.ForeColor = System.Drawing.Color.Black;
            this.emailTitle.Location = new System.Drawing.Point(71, 225);
            this.emailTitle.Name = "emailTitle";
            this.emailTitle.Size = new System.Drawing.Size(80, 27);
            this.emailTitle.TabIndex = 3;
            this.emailTitle.Text = "Email:";
            this.emailTitle.Click += new System.EventHandler(this.label4_Click);
            // 
            // passTitle
            // 
            this.passTitle.AutoSize = true;
            this.passTitle.BackColor = System.Drawing.Color.Transparent;
            this.passTitle.Font = new System.Drawing.Font("Arial Rounded MT Bold", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.passTitle.ForeColor = System.Drawing.Color.Black;
            this.passTitle.Location = new System.Drawing.Point(71, 319);
            this.passTitle.Name = "passTitle";
            this.passTitle.Size = new System.Drawing.Size(129, 27);
            this.passTitle.TabIndex = 4;
            this.passTitle.Text = "Password:";
            // 
            // emailFiled
            // 
            this.emailFiled.BackColor = System.Drawing.Color.White;
            this.emailFiled.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.emailFiled.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.emailFiled.ForeColor = System.Drawing.Color.DimGray;
            this.emailFiled.Location = new System.Drawing.Point(76, 255);
            this.emailFiled.Name = "emailFiled";
            this.emailFiled.Size = new System.Drawing.Size(367, 34);
            this.emailFiled.TabIndex = 5;
            // 
            // passFiled
            // 
            this.passFiled.BackColor = System.Drawing.Color.White;
            this.passFiled.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.passFiled.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.passFiled.ForeColor = System.Drawing.Color.DimGray;
            this.passFiled.Location = new System.Drawing.Point(76, 349);
            this.passFiled.Name = "passFiled";
            this.passFiled.Size = new System.Drawing.Size(367, 34);
            this.passFiled.TabIndex = 6;
            this.passFiled.UseSystemPasswordChar = true;
            // 
            // showPass
            // 
            this.showPass.AutoSize = true;
            this.showPass.BackColor = System.Drawing.Color.Transparent;
            this.showPass.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.showPass.ForeColor = System.Drawing.Color.Black;
            this.showPass.Location = new System.Drawing.Point(76, 389);
            this.showPass.Name = "showPass";
            this.showPass.Size = new System.Drawing.Size(135, 24);
            this.showPass.TabIndex = 7;
            this.showPass.Text = "Show Password";
            this.showPass.UseVisualStyleBackColor = false;
            this.showPass.CheckedChanged += new System.EventHandler(this.showPass_CheckedChanged);
            // 
            // login
            // 
            this.login.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.login.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.login.Location = new System.Drawing.Point(188, 440);
            this.login.Name = "login";
            this.login.Size = new System.Drawing.Size(157, 53);
            this.login.TabIndex = 8;
            this.login.Text = "Log In";
            this.login.UseVisualStyleBackColor = false;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(168, 499);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(106, 28);
            this.label4.TabIndex = 9;
            this.label4.Text = "New User?";
            this.label4.Click += new System.EventHandler(this.label4_Click_1);
            // 
            // signUpLink
            // 
            this.signUpLink.AutoSize = true;
            this.signUpLink.BackColor = System.Drawing.Color.Transparent;
            this.signUpLink.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.signUpLink.ForeColor = System.Drawing.Color.Blue;
            this.signUpLink.LinkColor = System.Drawing.Color.DarkBlue;
            this.signUpLink.Location = new System.Drawing.Point(280, 499);
            this.signUpLink.Name = "signUpLink";
            this.signUpLink.Size = new System.Drawing.Size(84, 28);
            this.signUpLink.TabIndex = 10;
            this.signUpLink.TabStop = true;
            this.signUpLink.Text = "Sign Up";
            this.signUpLink.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);
            // 
            // introForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::TaskManager.Properties.Resources.firstbg;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(890, 692);
            this.Controls.Add(this.signUpLink);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.login);
            this.Controls.Add(this.showPass);
            this.Controls.Add(this.passFiled);
            this.Controls.Add(this.emailFiled);
            this.Controls.Add(this.passTitle);
            this.Controls.Add(this.emailTitle);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "introForm";
            this.Text = "Task Manager";
            this.Load += new System.EventHandler(this.introForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void showPass_CheckedChanged(object sender, EventArgs e)
        {
            bool check = showPass.Checked;
            switch (check)
            {
                case true:
                    passFiled.UseSystemPasswordChar = false;
                    break;
                default:
                    passFiled.UseSystemPasswordChar = true; break;
            }
        }

        private void introForm_Load(object sender, EventArgs e)
        {

        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            this.Hide();
            SignUp su = new SignUp();

            su.ShowDialog();
            this.Show();
            //this.Hide;
            //this.Close();
        }

        private void label4_Click_1(object sender, EventArgs e)
        {

        }
    }
}
