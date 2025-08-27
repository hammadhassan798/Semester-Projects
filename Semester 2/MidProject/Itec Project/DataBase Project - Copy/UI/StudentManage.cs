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
    public partial class StudentManage : Form
    {
        public StudentManage()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string query = "Select * From itec_events";
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = DataBaseHelpper.GetDataTable(query);
            dataGridView1.Refresh();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string query = "Select * From event_categories";
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = DataBaseHelpper.GetDataTable(query);
            dataGridView1.Refresh();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string query = "Select * From sponsors";
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = DataBaseHelpper.GetDataTable(query);
            dataGridView1.Refresh();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SignIN form =new SignIN();
            form.Show();
            this.Hide();
        }
    }
}
