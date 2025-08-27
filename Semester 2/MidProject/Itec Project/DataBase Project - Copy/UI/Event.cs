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
    public partial class Event : Form
    {
        public Event()
        {
            InitializeComponent();
            this.Load += new EventHandler(Event_Load);

        }
        private void Event_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = true;
            ShowRows();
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

        private void Add_Click(object sender, EventArgs e)
        {
            int eventid = int.Parse(OldEventID.Text);
            int itecid = int.Parse(OldItecID.Text);
            string eventname = OldEventName.Text;
            int eventcatid = int.Parse(OldEventCatID.Text);
            string description = OldDescription.Text;
            string eventdate = (OldDate.Value.ToString("yyyy-MM-dd HH:mm:ss"));
            int venueid = int.Parse(OldVenueID.Text);
            int committeid = int.Parse(OldCommitteID.Text);
            EventMgBL even = new EventMgBL(eventid, committeid, venueid, eventcatid, itecid,
                eventname, description, eventdate);
            EventMgDL.addevents(even);
            ShowRows();
        }
        public void ShowRows()
        {
            string query = "Select *from itec_events";
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = DataBaseHelpper.GetDataTable(query);
            dataGridView1.Refresh();
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            int eventid = int.Parse(OldEventID.Text);
            EventMgDL.delete(eventid);
            ShowRows();
        }

        private void Check_Click(object sender, EventArgs e)
        {
            try
            {
                int eventid = int.Parse(OldEventID.Text);
                int itecid = int.Parse(OldItecID.Text);
                string eventname = OldEventName.Text;
                int eventcatid = int.Parse(OldEventCatID.Text);
                string description = OldDescription.Text;
                string eventdate = OldDate.Value.ToString("yyyy-MM-dd  HH:mm:ss");
                int venueid = int.Parse(OldVenueID.Text);
                int committeid = int.Parse(OldCommitteID.Text);
                List<EventMgBL> events = new EventMgDL().GetAll();
                bool state = false;
                foreach (EventMgBL even in events)
                {
                    if (even.EventId == eventid && even.ItecId == itecid && even.EventName == eventname && even.EventCatoryId == eventcatid)
                    {
                        MessageBox.Show("This Event is  exist.Fill New Values and press update");
                        state = true;
                        panel3.Visible = true;
                        panel3.BringToFront();
                        panel3.Refresh();
                        break;
                    }
                }
                if (state == false)
                {
                    MessageBox.Show("This Event is not exist."); panel3.Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void Update_Click(object sender, EventArgs e)
        {
            int eventid = int.Parse(NewEventID.Text);
            int oldeventid = int.Parse(OldEventID.Text);
            string eventname = NewEventName.Text;
            string description = NewDescription.Text;
            string eventdate = NewDate.Value.ToString("yyyy-MM-dd HH:mm:ss");
            int itecid = int.Parse(OldItecID.Text);
            int eventcatid = int.Parse(OldEventCatID.Text);
            int venueid = int.Parse(OldVenueID.Text);
            int committeid = int.Parse(OldCommitteID.Text);
            EventMgBL even = new EventMgBL(eventid, committeid, venueid, eventcatid, itecid,
                eventname, description, eventdate);
            EventMgDL.update(oldeventid, even);
            ShowRows();
        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void Event_Load_1(object sender, EventArgs e)
        {

        }
    }
}
