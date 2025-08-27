using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;

namespace DataBase_Project
{
    public class VenueAlloDL
    {
        public static List<VenueAlloBL> GetAll()
        {
            List<VenueAlloBL> venueAllos = new List<VenueAlloBL>();
            string query = "Select * from venue_allocations";
            DataTable dt = DataBaseHelpper.GetDataTable(query);
            foreach (DataRow item in dt.Rows)
            {
                int id = int.Parse(item["venue_allocation_id"].ToString());
                int eventid = int.Parse(item["event_id"].ToString());
                int venueid = int.Parse(item["venue_id"].ToString());
                string date = item["assigned_date"].ToString();
                string time = item["assigned_time"].ToString();
                VenueAlloBL venueAllo = new VenueAlloBL(id, eventid, venueid, date, time);
                venueAllos.Add(venueAllo);
            }
            return venueAllos;
        }
        public static void addVenueAllo(VenueAlloBL obj)
        {
            string query = $"insert into venue_allocations (venue_allocation_id,event_id,venue_id,assigned_date,assigned_time) " +
                $"values ('{obj.id}','{obj.eventid}','{obj.venueid}','{obj.date}','{obj.time}')";
            DataBaseHelpper.ExecuteDML(query);
        }
        public static void deleteVenueAllo(int id)
        {
            string query = $"delete from venue_allocations where venue_allocation_id='{id}'";
            DataBaseHelpper.ExecuteDML(query);
        }
        public static void updataVenueAllo(int oldid, VenueAlloBL obj)
        {
            string query = $"Update venue_allocations set venue_allocation_id='{obj.id}',event_id='{obj.eventid}',venue_id='{obj.venueid}',assigned_date='{obj.date}',assigned_time='{obj.time}' where venue_allocation_id='{oldid}'";
            DataBaseHelpper.ExecuteDML(query);
        }

    }
}
