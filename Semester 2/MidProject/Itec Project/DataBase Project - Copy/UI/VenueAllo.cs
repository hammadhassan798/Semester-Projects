using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DataBase_Project
{
    public partial class VenueAllo : Form
    {
        public VenueAllo()
        {
            InitializeComponent();
            Load_VenueAllo();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Add_Click(object sender, EventArgs e)
        {
            int olldvenueid = int.Parse(OldId.Text);
            int venueid = int.Parse(Oldvenueid.Text);
            int eventid = int.Parse(Oldeventid.Text);

            string date = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            string time = dateTimePicker3.Value.ToString("HH:mm:ss");
            VenueAlloBL venueAllo = new VenueAlloBL(olldvenueid, eventid, venueid, date, time);
            VenueAlloDL.addVenueAllo(venueAllo);
            ShowRows();
        }
        public void ShowRows()
        {
            List<VenueAlloBL> venueAllos = VenueAlloDL.GetAll();
            dataGridView1.DataSource = venueAllos;
            dataGridView1.Refresh();
        }
        public void Load_VenueAllo()
        {
            dataGridView1.AutoGenerateColumns = true;
            ShowRows();
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            int oldid = int.Parse(OldId.Text);
            VenueAlloDL.deleteVenueAllo(oldid);
            ShowRows();
        }

        private void Check_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(OldId.Text);
                int eventid = int.Parse(Oldeventid.Text);
                int venueid = int.Parse(Oldvenueid.Text);
                string date = dateTimePicker1.Value.ToString("yyyy-MM-dd");
                string time = dateTimePicker3.Value.ToString("HH:mm:ss");
                List<VenueAlloBL> venueAllos = VenueAlloDL.GetAll();
                foreach (VenueAlloBL venueAllo in venueAllos)
                {
                    if (venueAllo.id == id)
                    {
                        panel3.Visible = true;
                        panel3.BringToFront();
                        panel3.Refresh();
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            ShowRows();
        }

        private void Update_Click(object sender, EventArgs e)
        {
            panel3.Visible = false; 
            int oldid = int.Parse(OldId.Text);
            int newid = int.Parse(NewId.Text);
            int oldeventid = int.Parse(Oldeventid.Text);
            int venueid = int.Parse(Newvenueid.Text);
            string date = dateTimePicker2.Value.ToString("yyyy-MM-dd");
            string time = dateTimePicker4.Value.ToString("HH:mm:ss");
            VenueAlloBL venueAllo = new VenueAlloBL(newid, oldeventid, venueid, date, time);
            VenueAlloDL.updataVenueAllo(oldid, venueAllo);
            ShowRows();
        }

        private void Back_Click(object sender, EventArgs e)
        {
            AdminMainPage form = new AdminMainPage();
            form.Show();
            this.Hide();
        }
    }
}
