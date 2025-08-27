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
    public partial class EventCat : Form
    {
        public EventCat()
        {
            InitializeComponent();
            EventCat_Load();
        }

        private void EventCat_Load()
        {
            dataGridView1.AutoGenerateColumns = true;
            ShowRows();

        }

        private void Update_Click(object sender, EventArgs e)
        {
            panel3.Visible = false;
            int id = 0;
            int oldid = int.Parse(Oldid.Text);
            string selectedtex = comboBox2.SelectedItem.ToString();
            if (comboBox2.SelectedItem != null)
            {
                switch (selectedtex)
                {
                    case "Competition":
                        id = 5;
                        break;
                    case "Seminar":
                        id = 6;
                        break;
                    case "Exhibition":
                        id = 7;
                        break;
                    case "Non-Tech":
                        id = 8;
                        break;
                }
            }
            EventCatBL obj = new EventCatBL(id, selectedtex);
            EventCatDL.uodate(oldid, obj);
            ShowRows();
        }
        public void ShowRows()
        {
            List<EventCatBL> all = EventCatDL.GetAll();
            dataGridView1.DataSource = all;
            dataGridView1.Refresh();
        }

        private void Add_Click(object sender, EventArgs e)
        {
            int id = 0;
            string selectedtex = comboBox1.SelectedItem.ToString();
            if (comboBox1.SelectedItem != null)
            {
                if (selectedtex == "Competition")
                {
                    id = 5;
                }
                if (selectedtex == "Seminar")
                {
                    id = 6;
                }
                if (selectedtex == "Exhibition")
                {
                    id = 7;
                }
                if (selectedtex == "Non-Tech")
                {
                    id = 8;
                }
            }
            EventCatBL obj = new EventCatBL(id, selectedtex);
            EventCatDL.addeventcat(obj);
            ShowRows();
        }

        private void Check_Click(object sender, EventArgs e)
        {
            try
            {
                int id = 0;
                int oldid = int.Parse(Oldid.Text);
                
                List<EventCatBL> obj = EventCatDL.GetAll();
                foreach (EventCatBL objb in obj)
                {
                    if (oldid == objb.event_Category_ID)
                    {
                        panel3.Visible = true;
                        break;
                    }

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            int oldid=int.Parse(Oldid.Text);
            EventCatDL.Deleteevent(oldid);
            ShowRows();
        }
    }
}
