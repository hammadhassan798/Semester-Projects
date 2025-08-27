using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BCrypt.Net;
using static System.Windows.Forms.DataFormats;

namespace DataBase_Project
{
    public partial class SignIN : Form
    {
        public SignIN()
        {
            InitializeComponent();
        }
       
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }           
        private void btnSignin_Click(object sender, EventArgs e)
        {
            button1_Click(sender, e);
        }
        private void button1_Click(object sender, EventArgs e)
        {

            string email = EmailBox.Text;
            string password = PasswordBox.Text;
            int roleid = 0;
            string formatedtex = comboBox1.SelectedItem.ToString();
            if(formatedtex=="Student")
            {
                roleid = 3;
            }
            if (formatedtex == "Faculty")
            {
                roleid = 2;
            }
            if (formatedtex == "Sponsor")
            {
                roleid = 1;
            }
            if (formatedtex == "Admin")
            {
                roleid = 4;
            }

            User loggedInUser = UsersDL.FindUser(email, password,roleid);

            if (loggedInUser != null && roleid ==4)
            {
                MessageBox.Show($"Welcome, {loggedInUser.name}!", "Login Successful as an Admin", MessageBoxButtons.OK, MessageBoxIcon.Information);
                AdminMainPage form = new AdminMainPage();
                form.Show();
                this.Hide();
            }
            else if (loggedInUser != null && roleid == 2)
            {
                MessageBox.Show($"Welcome, {loggedInUser.name}!", "Login Successful as an Faculty", MessageBoxButtons.OK, MessageBoxIcon.Information);
                FacultyMainPage form = new FacultyMainPage();
                form.Show();
                this.Hide();
            }
            else if (loggedInUser != null && roleid == 3)
            {
                MessageBox.Show($"Welcome, {loggedInUser.name}!", "Login Successful as  student", MessageBoxButtons.OK, MessageBoxIcon.Information);
                StudentManage form = new StudentManage();
                form.Show();
                this.Hide();
            }
            else if (loggedInUser != null && roleid == 1)
            {
                MessageBox.Show($"Welcome, {loggedInUser.name}!", "Login Successful as sponsor ", MessageBoxButtons.OK, MessageBoxIcon.Information);
                SponsorMang form = new SponsorMang();
                form.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid email or password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }
    }
}
