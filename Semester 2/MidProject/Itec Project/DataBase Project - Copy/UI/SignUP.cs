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
//using DataBase_Project.BL;
//using DataBase_Project.DL;

namespace DataBase_Project
{
    public partial class SignUP : Form
    {
        public SignUP()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {


        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }

        private void NameBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void RegisterBox_Click(object sender, EventArgs e)
        {
            try
            {
                int roleid = -1;
                if (comboBox1 != null)
                {
                    string selectedrol = comboBox1.SelectedItem.ToString();

                    //if (selectedrol == "Admin")
                    //{
                    //    roleid = 1;
                    //}
                    if (selectedrol == "Student")
                    {
                        roleid = 3;
                    }
                    else if (selectedrol == "Faculty")
                    {
                        roleid = 2;
                    }
                    else if (selectedrol == "Sponsor")
                    {
                        roleid = 4;
                    }
                }
                string name = NameBox.Text;
                int id = int.Parse(UserID.Text);
                string passwordorig = PasswordBox.Text;
                string password = BCrypt.Net.BCrypt.HashPassword(passwordorig);
                string email = EmailBox.Text;

                User user = new User(id, name, email, password, roleid);
                UsersDL.AddUser(user);
                MessageBox.Show("Sigup Succssfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Form1 form = new Form1();
                form.Show();
                this.Close();
            }
            catch (FormatException)
            {
                MessageBox.Show("Please enter valid numeric values for User ID and Role ID.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Close();
        }
    }
}
