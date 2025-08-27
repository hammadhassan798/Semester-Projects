using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataBase_Project;
using MySqlX.XDevAPI.Common;

namespace MidtermProject
{
    internal class EventResDL
    {
        static public void AddResult(EventResBL Event)
        {
            string dml = $"INSERT INTO event_results (result_id,event_id,participant_id,team_id,position,score,remarks) VALUES('{Event.ID}','{Event.event_id}','{Event.participant_id}','{Event.team_id}','{Event.position}','{Event.score}','{Event.remarks}')";
            DataBaseHelpper.ExecuteDML(dml);
        }
        static public void UpdateResult(int old,EventResBL Event)
        {
            string dml = "UPDATE event_results SET result_id='"+Event.ID+"',event_id = '" + Event.event_id + "', participant_id = '" + Event.participant_id + "', team_id = '" + Event.team_id + "', position = '" + Event.position + "', score = '" + Event.score + "', remarks = '" + Event.remarks + "' where result_id = " + old + ";";
            DataBaseHelpper.ExecuteDML(dml);
        }
        static public void DeleteResult(int id)
        {
            string dml = "Delete from event_results where result_id = " + id + ";";
            DataBaseHelpper.ExecuteDML(dml);
        }
        static public List<EventResBL> GetResult()
        {
            List<EventResBL> store = new List<EventResBL>();
            string query = "Select * From event_results";
            DataTable dt = DataBaseHelpper.GetDataTable(query);
            foreach (DataRow dr in dt.Rows)
            {
                int ID = int.Parse(dr["result_id"].ToString());
                int itec_id = int.Parse(dr["event_id"].ToString());
                int cat_id = int.Parse(dr["participant_id"].ToString());
                int venue_id = int.Parse(dr["team_id"].ToString());
                int venue = int.Parse(dr["position"].ToString());
                float com_id = float.Parse(dr["score"].ToString());
                string remark = dr["remarks"].ToString();
                EventResBL Event = new EventResBL(ID, itec_id, cat_id, venue_id, venue, com_id, remark);
                store.Add(Event);
            }
            return store;
        }
    }
}