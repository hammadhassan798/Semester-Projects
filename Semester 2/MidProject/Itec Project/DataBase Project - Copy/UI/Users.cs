using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//using DataBase_Project.BL;
//using DataBase_Project.DL;

namespace DataBase_Project
{
    public partial class Users : Form
    {
        public Users()
        {
            InitializeComponent();
            this.Load += new EventHandler(Users_Load);
        }

        private void label14_Click(object sender, EventArgs e)
        {
            int roleid = -1;
            if(comboBox1!=null)
            {
                string selectedrol=comboBox1.SelectedItem.ToString(); 

                if(selectedrol == "Admin")
                {
                     roleid = 1;
                }
                else if (selectedrol == "User")
                {
                     roleid = 3;
                }
                else if (selectedrol == "Faculty")
                {
                    roleid = 2;
                }
                else if(selectedrol == "Sponsor")
                {
                    roleid = 4;
                }
            }
            
            int id = int.Parse(UserID.Text);
            string name = NameBox.Text;
            
            string email = EmailBox.Text;
            string password = BCrypt.Net.BCrypt.HashPassword(PasswordBox.Text);
            UseBL user = new UseBL(id, name, email, password, roleid);
            UseDL.adduse(user);
            ShowRows();
        }

        public void ShowRows()
        {
            string query = "SELECT * FROM users";
            dataGridView1.DataSource = DataBaseHelpper.GetDataTable(query);
        }

        private void label15_Click(object sender, EventArgs e)
        {
            int id = int.Parse(UserID.Text);
            UseDL.deleteuse(id);
            ShowRows();
        }


        private void Users_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = true;
            ShowRows();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        private void Users_Load_1(object sender, EventArgs e)
        {

        }

        private void label13_Click(object sender, EventArgs e)
        {
            AdminMainPage form = new AdminMainPage();
            form.Show();
            this.Hide();
        }

        private void RoleBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
