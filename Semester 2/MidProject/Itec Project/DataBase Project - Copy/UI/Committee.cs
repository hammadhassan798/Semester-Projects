using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DataBase_Project
{
    public partial class Committee : Form
    {
        public Committee()
        {
            InitializeComponent();
            this.Load += new EventHandler(Committee_Load); 
           
        }
        public void Committee_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = true;
            showRows();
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

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            int id = int.Parse(OldID.Text);
            int itecid = int.Parse(itc.Text);
            string name = OldName.Text;
            CommitteBL committe = new CommitteBL(id, name, itecid);
            CommitteDL.AddCommitte(committe);
            showRows();
        }

        private void CommitteeUpdate_Click(object sender, EventArgs e)
        {
            int id = int.Parse(OldID.Text);
            string name = OldName.Text;
            int newId = int.Parse(NewID.Text);
            string newName = NewName.Text;
            int itecid = int.Parse(itc.Text);
            CommitteBL committe = new CommitteBL(newId, newName, itecid);
            CommitteDL.updatecommitte(committe,id);
            MessageBox.Show("Committee Updated Successfully");
            showRows();
            panel3.Visible = false;
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {   
            MessageBox.Show("Committee Updated Successfully");
            CommitteDL.GetAll();   
                        
        }
        public void showRows()
        {
            string query = "SELECT * FROM committees";
            dataGridView1.DataSource =DataBaseHelpper.GetDataTable(query);
        }

        private void CommitteeDelete_Click(object sender, EventArgs e)
        {
            int id = int.Parse(OldID.Text);
            string name = OldName.Text;
            CommitteDL.deleteCommitte(id, name);
            showRows();
        }

        private void Committee_Load_1(object sender, EventArgs e)
        {

        }

       private void CheckData_Click(object sender, EventArgs e)
       {
           try
           {
                panel3.Visible = false;
            int currid = int.Parse(OldID.Text);
            string currname = OldName.Text;
            List<CommitteBL> store = CommitteDL.GetAll();
            bool state = false;
              foreach (CommitteBL c in store)
              {

                if (c.commiteID == currid && c.committeeName == currname)
                {
                    state = true;
                    panel3.Visible = true;
                     panel3.BringToFront(); 
                     panel3.Refresh();
                    break;
                }
              }
               if (state == false)
               {
                MessageBox.Show("The committee does not exist.Click add button to add it ");
               }
           }

           catch(Exception ex)
           {
                MessageBox.Show("Error is "+ex.Message);
           }
       }
    }
}
