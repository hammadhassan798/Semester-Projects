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
using static System.Windows.Forms.DataFormats;


namespace DataBase_Project
{
    public partial class Role : Form
    {
        public Role()
        {
            InitializeComponent();
            this.Load += new EventHandler(dataGridView1_CellContentClick);

        }

        private void label18_Click(object sender, EventArgs e)
        {
            AdminMainPage form = new AdminMainPage();
            form.Show();
            this.Hide();
        }

        private void label15_Click(object sender, EventArgs e)
        {
            int id = int.Parse(OldID.Text);
            string name = OldName.Text;
            RoleBL role = new RoleBL(id, name);
            RoleDL.addrole(role);
            showRows();
        }

        private void label16_Click(object sender, EventArgs e)
        {
            int id = int.Parse(OldID.Text);
            string name = OldName.Text;
            RoleBL role = new RoleBL(id, name);

            RoleDL.deleterole(role);
            showRows();
        }

        private void label21_Click(object sender, EventArgs e)
        {
            try
            {
                int old = int.Parse(OldID.Text);
                string oldname = OldName.Text;
                List<RoleBL> all = RoleDL.GetAll();
                bool state = false;
                foreach (RoleBL role in all)
                {
                    if (role.role_id == old && role.role_name == oldname)
                    {
                        MessageBox.Show("Data Found.Now fill the new entitites");
                        state = true;
                        UpdatePanel.Visible = true;
                        UpdatePanel.BringToFront();
                        UpdatePanel.Refresh();
                        break;
                    }
                }
                if (state == false)
                {
                    MessageBox.Show("Data Not Found");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            showRows();
        }

        private void label17_Click(object sender, EventArgs e)
        {
            int oldid = int.Parse(OldID.Text);
            string oldname = OldName.Text;
            int newid = int.Parse(NewID.Text);
            string newname = NewName.Text;
            RoleBL role = new RoleBL(newid, newname);
            RoleDL.updaterole(oldid, oldname, role);
            showRows();
        }

        private void dataGridView1_CellContentClick(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = true;
            showRows();
           
        }
       
     
            //List<RoleBL> all = RoleDL.GetAll();
            //dataGridView1.DataSource = null;
            //dataGridView1.DataSource = all;
            //dataGridView1.Refresh();
            public void showRows()
            {
              string query = "SELECT * FROM roles";
              dataGridView1.DataSource = DataBaseHelpper.GetDataTable(query);
            }
     
    }
}
