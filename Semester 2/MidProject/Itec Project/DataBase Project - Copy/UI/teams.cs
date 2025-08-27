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
    public partial class teams : Form
    {
        public teams()
        {
            InitializeComponent();
            Load_Teams();
        }
        public void ShowRows()
        {
            dataGridView1.AutoGenerateColumns = true;
            List<TeamBL> all = TeamDL.GetTeams();
            dataGridView1.DataSource = all;
            dataGridView1.Refresh();
        }
        public void Load_Teams()
        {
            dataGridView1.AutoGenerateColumns = true;
            ShowRows();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Add_Click(object sender, EventArgs e)
        {
            int oldteamid = int.Parse(OldId.Text);
            int oldeventid = int.Parse(Oldeventid.Text);
            string oldteamname = Oldteamname.Text;
            TeamBL team = new TeamBL(oldteamid, oldteamname, oldeventid);
            TeamDL.AddTeam(team);
            ShowRows();
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            int id = int.Parse(OldId.Text);
            TeamDL.deleteTeam(id);
            ShowRows();
        }

        private void Check_Click(object sender, EventArgs e)
        {
            try
            {
                int id = int.Parse(OldId.Text);
                string name = Oldteamname.Text;
                int eventid = int.Parse(Oldeventid.Text);
                List<TeamBL> teams = TeamDL.GetTeams();
                bool state = false;
                foreach (TeamBL team in teams)
                {
                    if (team.oldteamid == id)
                    {
                        state = true;
                        panel3.Visible = true;
                        panel3.BringToFront();
                        panel3.Refresh();
                        break;
                    }
                }
                if (!state)
                {
                    TeamBL team = new TeamBL(id, name, eventid);
                    TeamDL.AddTeam(team);
                    ShowRows();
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
            panel3.Visible = false;
            int oldid = int.Parse(OldId.Text);
            int newid = int.Parse(NewId.Text);
            string newname = Newteamname.Text;
            int neweventid = int.Parse(Oldeventid.Text);
            MessageBox.Show(newid.ToString(), OldId.ToString());
            TeamBL team = new TeamBL(newid, newname, neweventid);
            string teamInfo = $"ID: {team.oldteamid}\nName: {team.oldteamname}\nEvent ID: {team.oldeventid}";
            MessageBox.Show(teamInfo, "Team Information");

            TeamDL.UpdateTeam(oldid, team);
            ShowRows();
        }

        private void Back_Click(object sender, EventArgs e)
        {
            AdminMainPage adminMainPage = new AdminMainPage();
            adminMainPage.Show();
            this.Hide();
        }
    }
}
