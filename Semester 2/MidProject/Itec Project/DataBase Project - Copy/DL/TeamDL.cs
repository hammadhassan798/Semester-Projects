using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase_Project
{
   public class TeamDL
    {
        public static List<TeamBL> GetTeams()
        {
            List<TeamBL> teams = new List<TeamBL>();
            string query = "Select * from teams";
            DataTable dt=DataBaseHelpper.GetDataTable(query);
            foreach (DataRow item in dt.Rows)
            {
                int teamid = int.Parse(item["team_id"].ToString());
                int eventid = int.Parse(item["event_id"].ToString());
                string name = item["team_name"].ToString();
                TeamBL team = new TeamBL(teamid, name, eventid);
                teams.Add(team);
            }
            return teams;
        }
        public static void deleteTeam(int teamid)
        {
            string query = $"Delete from teams where team_id={teamid}";
            DataBaseHelpper.ExecuteDML(query);
        }
        public static void UpdateTeam(int teamid, TeamBL team)
        {
            string query = $"Update teams set team_id={team.oldteamid},event_id={team.oldeventid} ,team_name='{team.oldteamname}' where team_id={teamid}";
            DataBaseHelpper.ExecuteDML(query);
        }
        public static void AddTeam(TeamBL team)
        {
            string query = $"Insert into teams(team_id,event_id,team_name) values({team.oldteamid},{team.oldeventid},'{team.oldteamname}')";
            DataBaseHelpper.ExecuteDML(query);
        }
    }
}
