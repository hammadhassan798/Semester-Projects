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
    public partial class EventPart : Form
    {
        public EventPart()
        {
            InitializeComponent();
            this.Load += new EventHandler(EventPart_Load);
        }
        public void ShowRows()
        {
            List<EventPartBL> eventParts = EventPartDL.GettAll();
            dataGridView1.DataSource = eventParts;
            dataGridView1.Refresh();
        }
        private void Add_Click(object sender, EventArgs e)
        {
            int oldregisid = int.Parse(OldId.Text);
            int eventid = int.Parse(Oldeventid.Text);
            int partid = int.Parse(Oldparid.Text);
            float fee = float.Parse(Oldfee.Text);
            string selectedtext = comboBox1.SelectedItem.ToString();
            int status = 0;
            if (comboBox1.SelectedItem != null)
            {
                if (selectedtext == "Pending")
                {
                    status = 13;
                }
                if (selectedtext == "Paid")
                {
                    status = 14;
                }
                if (selectedtext == "Canceled")
                {
                    status = 15;
                }
               
            }
            else
            {
                MessageBox.Show("Please select a valid status");
            }
            EventPartBL obj = new EventPartBL(oldregisid, eventid, partid, status, fee);
            EventPartDL.addpart(obj);
            MessageBox.Show("Data Added Successfully");
            ShowRows();
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            int regisid = int.Parse(OldId.Text);
            EventPartDL.deletepart(regisid);
            MessageBox.Show("Data Deleted Successfully");
            ShowRows();
        }

        private void Check_Click(object sender, EventArgs e)
        {
            try
            {
                int regisid = int.Parse(OldId.Text);
                List<EventPartBL> eventParts = EventPartDL.GettAll();
                bool state = false;
                foreach (EventPartBL items in eventParts)
                {
                    if (items.registrationID == regisid)
                    {
                        MessageBox.Show("Data Found.Fill new attributes");
                        panel3.Visible = true;
                        state = true;
                        panel3.BringToFront();
                        panel3.Refresh();
                        break;
                    }
                }
                if (state == false)
                {
                    MessageBox.Show("Data Not Found");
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
            int oldregiid = int.Parse(OldId.Text);
            int newventid = int.Parse(NewIDevent.Text);
            int newregiid = int.Parse(NewId.Text);
            float newfee = float.Parse(NewFee.Text);
            int oldparid = int.Parse(newpartid.Text);
            int status = 0;
            string selectedtext = comboBox2.SelectedItem.ToString();
            if (comboBox2.SelectedItem != null)
            {
                if (selectedtext == "Pending")
                {
                    status = 13;
                }
                if (selectedtext == "Paid")
                {
                    status = 14;
                }
                if (selectedtext == "Canceled")
                {
                    status = 15;
                }
                
            }
            else
            {
                MessageBox.Show("Please select a valid status");
            }
            EventPartBL obj = new EventPartBL(newregiid, newventid, oldparid, status, newfee);
            EventPartDL.updatepart(oldregiid, obj);
            MessageBox.Show("Data Updated Successfully");
            ShowRows();
        }

        private void EventPart_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = true;
            ShowRows();
        }

        private void Back_Click(object sender, EventArgs e)
        {
            AdminMainPage form= new AdminMainPage();
            form.Show();
            this.Hide();
        }
    }
}
