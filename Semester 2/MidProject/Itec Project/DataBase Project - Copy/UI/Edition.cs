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
    public partial class Edition : Form
    {
        public Edition()
        {
            InitializeComponent();
            this.Load += new EventHandler(Edition_Load);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            AdminMainPage form = new AdminMainPage();
            form.Show();
            this.Hide();
        }

        private void Edition_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = true;
            ShowRows();
        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void Add_Click(object sender, EventArgs e)
        {
            int id = int.Parse(OldID.Text);
            int year = int.Parse(OldYear.Text);
            string theme = OldTheme.Text;
            string description = OldDescription.Text;
            EditionBL edition = new EditionBL(id, year, theme, description);
            EditionDL.AddEdition(edition);
            ShowRows();
        }
        public void ShowRows()
        {
            string query = "SELECT * FROM itec_editions";
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = DataBaseHelpper.GetDataTable(query);
            dataGridView1.Refresh();
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            int id = int.Parse(OldID.Text);
            EditionDL.DeleteEdition(id);
            ShowRows();
        }

        private void Check_Click(object sender, EventArgs e)
        {
            try
            {
                int oldid = int.Parse(OldID.Text);
                int oldyear = int.Parse(OldYear.Text);
                string oldtheme = OldTheme.Text;
                string olddescription = OldDescription.Text;
                List<EditionBL> all = EditionDL.GetAll();
                bool state = false;
                foreach (EditionBL edition in all)
                {
                    if (edition.id == oldid && edition.year == oldyear && edition.theme == oldtheme && edition.description == olddescription)
                    {
                        MessageBox.Show("Data Found.Now fill the new entitites");
                        state = true;
                        panel3.Visible = true;
                        panel3.BringToFront();
                        panel3.Refresh();
                        break;
                    }
                }
                if (state == false)
                {
                    MessageBox.Show("Data Not Found");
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
            int oldid=int.Parse(OldID.Text);
            int newid = int.Parse(NewID.Text);
            int year = int.Parse(NewYear.Text);
            string theme = NewTheme.Text;
            string description = NewDescription.Text;
            EditionBL edition = new EditionBL(newid, year, theme, description);
            EditionDL.UpdateEdition(edition, oldid);
            ShowRows();
            panel3.Visible = false;
        }
    }
}
