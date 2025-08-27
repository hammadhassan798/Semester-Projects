using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataBase_Project.BL;
using DataBase_Project.DL;

namespace DataBase_Project
{
    public partial class Sponcer : Form
    {
        public Sponcer()
        {
            InitializeComponent();
            Load_Sponcer();
        }
        public void Load_Sponcer()
        {

            dataGridView1.AutoGenerateColumns = true;
            ShowRows();


        }

        private void Add_Click(object sender, EventArgs e)
        {
            int id = int.Parse(OldId.Text);
            string name = OldName.Text;
            string contact = OldContact.Text;
            SponsorBL spon = new SponsorBL(id, name, contact);
            SponsorDL.AddSponsor(spon);
            ShowRows();
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            int id = int.Parse(OldId.Text);
            SponsorDL.deletesponsor(id);
            ShowRows();
        }

        private void Check_Click(object sender, EventArgs e)
        {
            try
            {
                int oldid = int.Parse(OldId.Text);
                string oldname = OldName.Text;
                string contact = OldContact.Text;
                List<SponsorBL> sponsors = SponsorDL.GetAll();
                bool state = false;
                foreach (SponsorBL sponsor in sponsors)
                {
                    if (sponsor.id == oldid && OldName.Text == sponsor.name && OldContact.Text == sponsor.contact)
                    {
                        state = true;
                        panel3.Visible = true;
                        panel3.BringToFront();
                        panel3.Refresh();
                        break;

                    }
                }
                if (!state)
                {
                    MessageBox.Show("Data not found");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Please Enter a valid ID");
            }
            ShowRows();
        }

        private void Update_Click(object sender, EventArgs e)
        {
            panel3.Visible = false;
            int oldid = int.Parse(OldId.Text);
            string newname = NewName.Text;
            string newcontact = NewContact.Text;
            int newid = int.Parse(NewId.Text);
            SponsorBL sponsor = new SponsorBL(newid, newname, newcontact);
            SponsorDL.updatesponsor(oldid, sponsor);
            ShowRows();
        }
        public void ShowRows()
        {
            try
            {

                List<SponsorBL> sponsors = SponsorDL.GetAll();
                dataGridView1.DataSource = sponsors;
                dataGridView1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error in show rows " + ex.Message);
            }
            //string query = "Select * From sponsors";
            //dataGridView1.DataSource = DataBaseHelpper.GetDataTable(query);
            //dataGridView1.Refresh();

        }

        private void Back_Click(object sender, EventArgs e)
        {
            AdminMainPage form = new AdminMainPage();
            form.Show();
            this.Close();
        }

        private void Sponcer_Load(object sender, EventArgs e)
        {

        }
    }

}
