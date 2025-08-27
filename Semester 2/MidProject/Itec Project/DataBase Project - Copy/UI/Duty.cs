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

namespace DataBase_Project
{
    public partial class Duty : Form
    {
        public Duty()
        {
            InitializeComponent();
        }

        private void Add_Click(object sender, EventArgs e)
        {
            int oldid = int.Parse(OldId.Text);
            int oldcomitid = int.Parse(OldComID.Text);
            string assign = comboBox3.SelectedItem.ToString();
            int id = 0;
            string task = Oldtask.Text;
            string dead = dateTimePicker1.Value.ToString("yyyy-MM-dd HH:MM:ss");
            int statudid = 0;
            if (comboBox3.SelectedItem != null)
            {
                if(assign== "Faculty Advisor")
                {
                    id = 16;
                }

                if (assign == "Student Lead")
                {
                    id = 17;
                }

                if (assign == "Volunteer")
                {
                    id = 18;
                }
            }


            if (comboBox2.SelectedItem != null)
            {
            string selectText = comboBox2.SelectedItem.ToString();
                if (selectText == "Pending")
                {
                    statudid = 19;
                }
                if (selectText == "In Progress")
                {
                    statudid = 20;
                }
                if (selectText == "Completed")
                {
                    statudid = 21;
                }
            }
            DutyBL duty = new DutyBL(oldid, oldcomitid, assign, task, dead, statudid);
            DutyDL.addDuty(duty);
            ShowRows();
        }

        private void Duty_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = true;
            ShowRows();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Delete_Click(object sender, EventArgs e)
        {
            int oldid = int.Parse(OldId.Text);
            DutyDL.delteDuty(oldid);
            ShowRows();
        }
        public void ShowRows()
        {
            List<DutyBL> duties = DutyDL.GetAll();
            dataGridView1.DataSource = duties;
            dataGridView1.Refresh();
        }
        private void Check_Click(object sender, EventArgs e)
        {
            try
            {
                int oldid = int.Parse(OldId.Text);
                int oldcomitid = int.Parse(OldComID.Text);
                string text = Oldtask.Text;
                int statudid = -1;

                if (comboBox2.SelectedItem != null)
                {
                string selectText = comboBox2.SelectedItem.ToString();
                    if (selectText == "Pending")
                    {
                        statudid = 19;
                    }
                    if (selectText == "In Progress")
                    {
                        statudid = 20;
                    }
                    if (selectText == "Completed")
                    {
                        statudid = 21;
                    }
                }
                List<DutyBL> duties = DutyDL.GetAll();
                bool state = false;
                foreach (DutyBL d in duties)
                {
                    if (d.dutyid == oldid)
                    {
                        MessageBox.Show("This Duty is exist");
                        panel3.Visible = true;
                        panel3.BringToFront();
                        panel3.Refresh();
                        state = true;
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
                MessageBox.Show("Eroor",ex.Message);
            }
            ShowRows();
        }

        private void Update_Click(object sender, EventArgs e)
        {
            panel3.Visible = false;
            int oldid = int.Parse(OldId.Text);
            int newid = int.Parse(NewId.Text);
            int oldcomid = int.Parse(OldComID.Text);
            string newass = comboBox4.SelectedItem.ToString();
            string newtask = NewTask.Text;
            int id=0;
            string newdead = dateTimePicker2.Value.ToString("yyyy-MM-dd");
            int newstatus = -1;
            if(comboBox4.SelectedItem!=null)
            {
                if (newass == "Faculty Advisor")
                {
                    id = 16;
                }

                if (newass == "Student Lead")
                {
                    id = 17;
                }

                if (newass == "Volunteer")
                {
                    id = 18;
                }
            }
            string selectText = comboBox1.SelectedItem.ToString();

            if (comboBox1.SelectedItem != null)
            {
                if (selectText== "Pending")
                {
                    newstatus = 19;
                }
                if (selectText == "In Progress")
                {
                    newstatus = 20;
                }
                if (selectText == "Completed")
                {
                    newstatus = 21;
                }
            }
            DutyBL duty = new DutyBL(newid, oldcomid, newass, newtask, newdead, newstatus);
            DutyDL.updateDuty(oldid, duty);
            ShowRows();

        }

        private void Back_Click(object sender, EventArgs e)
        {
           AdminMainPage form = new AdminMainPage();
            form.Show();
            this.Close();
        }
    }
}
