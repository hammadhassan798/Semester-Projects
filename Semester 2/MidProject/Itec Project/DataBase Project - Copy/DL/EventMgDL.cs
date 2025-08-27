using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using DataBase_Project.BL;

namespace DataBase_Project
{
    public class EventMgDL
    {
        public List<EventMgBL> GetAll()
        {
            List<EventMgBL> events = new List<EventMgBL>();
            string query = "Select *from itec_events";
            DataTable dt = DataBaseHelpper.GetDataTable(query);
            foreach (DataRow dr in dt.Rows)
            {
                int eventid = int.Parse(dr["event_id"].ToString());
                int itecid = int.Parse(dr["itec_id"].ToString());
                string eventname = dr["event_name"].ToString();
                int eventcatid = int.Parse(dr["event_category_id"].ToString());
                string description = dr["description"].ToString();
                string eventdate = dr["event_date"].ToString();
                int venueid = int.Parse(dr["venue_id"].ToString());
                int committeid = int.Parse(dr["committee_id"].ToString());
                EventMgBL even = new EventMgBL(eventid, committeid, venueid, eventcatid, itecid,
                    eventname, description, eventdate);
                events.Add(even);
            }
            return events;
        }
        public static void addevents(EventMgBL obj)
        {
            string query = $"Insert into itec_events(event_id,itec_id,event_name,event_category_id," +
                $"description,event_date,venue_id,committee_id)Values('{obj.EventId}','{obj.ItecId}','{obj.EventName}','{obj.EventCatoryId}','{obj.Description}'," +
                $"'{obj.EventDate}','{obj.VenueId}','{obj.CommitteId}')";
            DataBaseHelpper.ExecuteDML(query);
        }
        public static void delete(int id)
        {
            string query = $"Delete from itec_events where event_id={id}";
            DataBaseHelpper.ExecuteDML(query);
        }
        public static void update(int oldid, EventMgBL obj)
        {
            string query = $"Update itec_events set event_id={obj.EventId},itec_id={obj.ItecId},event_name={obj.EventName},event_category_id={obj.EventCatoryId},description={obj.Description}," +
                $"event_date={obj.EventDate},venue_id={obj.VenueId},committee_id={obj.CommitteId}";
            DataBaseHelpper.ExecuteDML(query);
        }
    }
} 
