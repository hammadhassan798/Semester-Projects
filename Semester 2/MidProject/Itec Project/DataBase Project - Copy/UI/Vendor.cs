using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DataBase_Project.DL;

namespace DataBase_Project
{
    public partial class Vendor : Form
    {
        public Vendor()
        {
            InitializeComponent();
            Load_Vendor();
        }
        public void showrows()
        {
            dataGridView1.DataSource = null;
            List<vendorsBL> vendors = vendorsDL.GetAll();
            dataGridView1.DataSource = vendors;
            dataGridView1.Refresh();
        }
        public void Load_Vendor()
        {
            dataGridView1.AutoGenerateColumns = true;

            showrows();
            dataGridView1.Refresh();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_Click(object sender, EventArgs e)
        {
            OldID.Text = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
            itc.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
            OldName.Text = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
            textBox1.Text = dataGridView1.SelectedRows[0].Cells[3].Value.ToString();
        }

        private void CommitteeUpdate_Click(object sender, EventArgs e)
        {
            int id = int.Parse(OldID.Text);
            string name = OldName.Text;
            string contact = textBox1.Text;
            string service = itc.Text;
            vendorsBL vendor = new vendorsBL(id, name, contact, service);


            vendorsDL.updatevendors(id, vendor);
            showrows();
        }

        private void CommitteeAdd_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(OldID.Text);
                string name = OldName.Text;
                string contact = textBox1.Text;
                string service = itc.Text;
                vendorsBL vendor = new vendorsBL(id, name, contact, service);


                vendorsDL.addvendors(vendor);
                showrows();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            OldID.Text = dataGridView1.SelectedRows[0].Cells[0].Value.ToString();
            itc.Text = dataGridView1.SelectedRows[0].Cells[1].Value.ToString();
            OldName.Text = dataGridView1.SelectedRows[0].Cells[2].Value.ToString();
            textBox1.Text = dataGridView1.SelectedRows[0].Cells[3].Value.ToString();

        }

        private void button4_Click(object sender, EventArgs e)
        {
            AdminMainPage adminMainPage = new AdminMainPage();
            adminMainPage.Show();
            this.Hide();
        }

        private void CommitteeDelete_Click(object sender, EventArgs e)
        {
            int id = int.Parse(OldID.Text);
            vendorsDL.deletevendors(id);
            showrows();
        }
    }
}
