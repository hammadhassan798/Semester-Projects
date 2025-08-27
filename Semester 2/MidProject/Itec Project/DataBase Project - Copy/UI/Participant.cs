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
    public partial class Participant : Form
    {
        public Participant()
        {
            InitializeComponent();
            this.Load += new EventHandler(Load_Participant);
        }
        public void Load_Participant(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = true;
            string query = "Select *from roles";
            comboBox1.DataSource = DataBaseHelpper.GetDataTable(query);
            comboBox1.ValueMember = "role_id";
            comboBox1.DisplayMember = "role_name";
            ShowRows();
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            AdminMainPage form = new AdminMainPage();
            form.Show();
            this.Hide();
        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void Add_Click(object sender, EventArgs e)
        {
            int partid = int.Parse(OldPartID.Text);
            int itecid = int.Parse(OldItecId.Text);
            string name = OldName.Text;
            string email = OldEmail.Text;
            string phone = OldContact.Text;
            string institute = OldInstitute.Text;
            int roleid = int.Parse(comboBox1.SelectedValue.ToString());
            PartBL part = new PartBL(partid, itecid, name, email, phone, institute, roleid);
            PartDL.AddPart(part);
            ShowRows();
        }
        public void ShowRows()
        {
            string query = "Select * From participants";
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = DataBaseHelpper.GetDataTable(query);
            dataGridView1.Refresh();
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            int partid = int.Parse(OldPartID.Text);
            PartDL.DeletePart(partid);
            ShowRows();
        }

        private void Check_Click(object sender, EventArgs e)
        {
            try
            {
                int partid = int.Parse(OldPartID.Text);
                int itecid = int.Parse(OldItecId.Text);
                string name = OldName.Text;
                string email = OldEmail.Text;
                string phone = OldContact.Text;
                string institute = OldInstitute.Text;
                int roleid = int.Parse(comboBox1.SelectedValue.ToString());
                PartBL part = new PartBL(partid, itecid, name, email, phone, institute, roleid);
                List<PartBL> all = PartDL.GetAll();
                bool found = false;
                foreach (PartBL parts in all)
                {
                    if (parts.partid == part.partid)
                    {
                        MessageBox.Show("Data found successfully.Fill the new entities and press update");
                        found = true;
                        panel4.Visible = true;
                        panel4.BringToFront();
                        panel4.Refresh();
                        break;
                    }
                }
                if (!found)
                {
                    MessageBox.Show("Data not found");
                }
                ShowRows();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Update_Click(object sender, EventArgs e)
        {
            int oldpartid = int.Parse(OldPartID.Text);
            int partid = int.Parse(NewPartId.Text);
            int itecid = int.Parse(OldItecId.Text);
            string name = NewName.Text;
            string email = NewEmail.Text;
            string phone = NewContact.Text;
            int roleid = int.Parse(comboBox1.SelectedValue.ToString());
            string institute = NewInstitute.Text;
            PartBL part = new PartBL(partid, itecid, name, email, phone, institute, roleid);
            PartDL.UpdatePart(oldpartid, part);
            ShowRows();
            panel4.Visible = false;
        }
    }
}
