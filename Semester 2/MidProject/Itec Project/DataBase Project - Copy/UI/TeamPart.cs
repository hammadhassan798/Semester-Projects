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
    public partial class TeamPart : Form
    {
        public TeamPart()
        {
            InitializeComponent();
            LoadParticipants();
        }

        private void LoadParticipants()
        {
            dataGridView1.AutoGenerateColumns = true;
            string query = "Select * from participants";
            DataTable dt= DataBaseHelpper.GetDataTable(query);
            comboBox1.DataSource = dt;
            comboBox1.ValueMember = "participant_id";
            comboBox1.DisplayMember = "participant_id";
            ShowRows();
        }

        private void Add_Click(object sender, EventArgs e)
        {
            int teamid = int.Parse(OldId.Text);
            int partid = int.Parse(comboBox1.SelectedValue.ToString());

            TeamPartBL obj = new TeamPartBL(teamid, partid);
            TeamPartDL.addpart(obj);
            ShowRows();
        }
        public void ShowRows()
        {
            dataGridView1.AutoGenerateColumns = true;
            List<TeamPartBL> teams = TeamPartDL.GetALL();
            dataGridView1.DataSource = teams;
            dataGridView1.Refresh();
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            int id = int.Parse(OldId.Text);
            TeamPartDL.deletepart(id);
            ShowRows();
        }

        private void Back_Click(object sender, EventArgs e)
        {
            AdminMainPage form=new AdminMainPage();
            form.Show();
            this.Hide();
        }
    }
}
