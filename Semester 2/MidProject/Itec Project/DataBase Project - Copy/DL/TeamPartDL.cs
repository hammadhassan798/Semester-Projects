using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase_Project
{
    class TeamPartDL
    {
        public static List<TeamPartBL> GetALL()
        {
            List<TeamPartBL> teamParts = new List<TeamPartBL>();
            string query = "SELECT * FROM team_participants";
            DataTable dt = DataBaseHelpper.GetDataTable(query);
            foreach (DataRow row in dt.Rows)
            {
                int teamid = int.Parse(row["team_id"].ToString());
                int partid = int.Parse(row["participant_id"].ToString());

                TeamPartBL obj = new TeamPartBL(teamid, partid);
                teamParts.Add(obj);
            }
            return teamParts;
        }
        public static void addpart(TeamPartBL obj)
        {
            string query = $"INSERT INTO team_participants (team_id, participant_id) VALUES ('{ obj.teamid }', '{ obj.partid }')";
            DataBaseHelpper.ExecuteDML(query);
        }
        public static void deletepart(int teamid)
        {
            string query = $"DELETE FROM team_participants WHERE team_id = '{teamid}'";
            DataBaseHelpper.ExecuteDML(query);
        }
    }
}
