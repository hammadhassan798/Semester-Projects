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
    public partial class Venue : Form
    {
        public Venue()
        {
            InitializeComponent();
            this.Load += new EventHandler(Venue_Load);

        }

        private void button4_Click(object sender, EventArgs e)
        {
            AdminMainPage form = new AdminMainPage();
            form.Show();
            this.Hide();
        }

        private void OldID_TextChanged(object sender, EventArgs e)
        {

        }

        private void AddButton_Click(object sender, EventArgs e)
        {
            int id = int.Parse(OldID.Text);
            string name = OldName.Text;
            string location = OldLocation.Text;
            int capacity =int.Parse(OldCapacity.Text);
            VenueBL venue = new VenueBL(id, name, capacity, location);
            VenueDL.addVenue(venue);
            showRows();
        }
        public void showRows()
        {
            string query = "SELECT * FROM venues";
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = DataBaseHelpper.GetDataTable(query);
            dataGridView1.Refresh();
        }

        private void DeleteButton_Click(object sender, EventArgs e)
        {
            int id = int.Parse(OldID.Text);
            string name = OldName.Text;
            string location = OldLocation.Text;
            int capacity = int.Parse(OldCapacity.Text);
            VenueBL venue = new VenueBL(id, name, capacity, location);
            VenueDL.deleteVenue(venue);
            showRows();
        }


        private void CheckData_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(OldID.Text);
                string name = OldName.Text;
                List<VenueBL> store = VenueDL.GetAll();
                bool state = false;
                foreach (VenueBL ven in store)
                {
                    if (ven.VenueID == id && ven.VenueName == name)
                    {
                        MessageBox.Show("Data Found.Now fill the new entitites");
                        state = true;
                        panel3.Visible = true;
                        panel3.BringToFront();
                        panel3.Refresh();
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

        private void UpdateButton_Click(object sender, EventArgs e)
        {
            int oldid = int.Parse(OldID.Text);
            string oldname = OldName.Text;
            int id = int.Parse(NewID.Text);
            string name = NewName.Text;
            string location = NewLocation.Text;
            int capacity = int.Parse(NewCapacity.Text);
            VenueBL venue = new VenueBL(id, name, capacity, location);
            VenueDL.updateVenue(oldid,oldname,venue);
            showRows();
        }
        public void LoadVenue()
        {
            List<VenueBL> store = VenueDL.GetAll();
            if (store != null && store.Count > 0)
            {

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = store;
            }
            else
            {
                MessageBox.Show("No Venues found.");
            }
            showRows();
           
        }
        public void Venue_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = true;
            LoadVenue();
            showRows();
        }

    }
    
}
