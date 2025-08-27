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
    public partial class SponsorMang : Form
    {
        public SponsorMang()
        {
            InitializeComponent();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string query = "Select * from itec_editions";
            DataTable dt = DataBaseHelpper.GetDataTable(query);
            dataGridView1.DataSource = dt;
            dataGridView1.Refresh();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            dataGridView1.DataSource = null;
            string query = "Select * from event_categories";
            DataTable dt = DataBaseHelpper.GetDataTable(query);
            dataGridView1.DataSource = dt;
            dataGridView1.Refresh();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Close();
        }
    }
}
