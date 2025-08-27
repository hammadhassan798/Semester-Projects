using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MidtermProject;

namespace DataBase_Project
{
    public partial class EventRes : Form
    {
        public EventRes()
        {
            InitializeComponent();
            this.Load += new EventHandler(EventRes_Load);
            foriegn();
        }
        public void foriegn()
        {
            string query1 = "Select *from itec_events";
            comboBox1.DataSource = DataBaseHelpper.GetDataTable(query1);
            comboBox1.DisplayMember = "event_name";
            comboBox1.ValueMember = "event_id";


            string query2 = "Select * from participants";
            comboBox2.DataSource = DataBaseHelpper.GetDataTable(query2);
            comboBox2.DisplayMember = "name";
            comboBox2.ValueMember = "participant_id";


            string query3 = "Select * from teams";
            comboBox3.DataSource = DataBaseHelpper.GetDataTable(query3);
            comboBox3.DisplayMember = "team_name";
            comboBox3.ValueMember = "team_id";


        }

        private void Add_Click(object sender, EventArgs e)
        {
            int combo1 = int.Parse(comboBox1.SelectedValue.ToString());
            int combo2 = int.Parse(comboBox2.SelectedValue.ToString());
            int combo3 = int.Parse(comboBox3.SelectedValue.ToString());
            int oldresid = int.Parse(OldResultID.Text);
            int pos = int.Parse(OldPosition.Text);
            float score = float.Parse(OldScore.Text);
            string remarks = OldRemarks.Text;
            EventResBL obj = new EventResBL(oldresid, combo1, combo2, combo3, pos, score, remarks);
            EventResDL.AddResult(obj);
            ShowRows();
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            int reid = int.Parse(OldResultID.Text);
            EventResDL.DeleteResult(reid);
            ShowRows();
        }

        private void Check_Click(object sender, EventArgs e)
        {
            try
            {
                int transid = int.Parse(OldResultID.Text);
                int combo1 = int.Parse(comboBox1.SelectedValue.ToString());
                int combo2 = int.Parse(comboBox2.SelectedValue.ToString());
                int combo3 = int.Parse(comboBox3.SelectedValue.ToString());
                List<EventResBL> all = EventResDL.GetResult();
                bool state = false;
                foreach (EventResBL obj in all)
                {
                    if (obj.ID == transid && obj.event_id == combo1 && obj.participant_id == combo2 && obj.team_id == combo3)
                    {

                        panel1.Visible = true;
                        MessageBox.Show("Data found .Fill the new attributes and old comboBox ");
                        panel1.BringToFront();
                        panel1.Refresh();
                        state = true;
                    }
                }
                if (!state)
                {
                    MessageBox.Show("Data not found");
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
            int newtransid = int.Parse(NewResultId.Text);
            int old = int.Parse(OldResultID.Text);
            int newpos = int.Parse(NewPosition.Text);
            float newscore = float.Parse(NewScore.Text);
            string newremarks = NewRemarks.Text;
            int combo1 = int.Parse(comboBox1.SelectedValue.ToString());
            int combo2 = int.Parse(comboBox2.SelectedValue.ToString());
            int combo3 = int.Parse(comboBox3.SelectedValue.ToString());
            EventResBL obj = new EventResBL(newtransid, combo1, combo2, combo3, newpos, newscore, newremarks);
            EventResDL.UpdateResult(old,obj);
            ShowRows();
            panel1.Visible=false;
        }
        public void ShowRows()
        {
            List<EventResBL> all = EventResDL.GetResult();
            dataGridView1.DataSource = all;
            dataGridView1.Refresh();
        }

        private void Back_Click(object sender, EventArgs e)
        {
            AdminMainPage form = new AdminMainPage();
            form.Show();
            this.Hide();
        }

        private void EventRes_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = true;
            ShowRows();
            dataGridView1.Refresh();
        }
    }
}
