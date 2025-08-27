using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase_Project
{
    public class VenueDL
    {
        public static List<VenueBL> GetAll()
        {
            List<VenueBL> store = new List<VenueBL>();
            string query = "Select *From venues";
            DataTable dtVenue=DataBaseHelpper.GetDataTable(query);
            foreach(DataRow dr in dtVenue.Rows)
            {
                int id = int.Parse(dr["venue_id"].ToString());
                string name = dr["venue_name"].ToString();
                int capacity =int.Parse(dr["capacity"].ToString());
                string location = dr["location"].ToString();
                VenueBL venue = new VenueBL(id, name, capacity, location);
                store.Add(venue);
            }
            return store;
        }
        public static void addVenue(VenueBL venue)
        {
            string query = $"Insert INTO venues(venue_id,venue_name,capacity,location)" +
                          $"Values ('{venue.VenueID}','{venue.VenueName}','{venue.VenueCapacity}','{venue.VenueLocation}')";
            DataBaseHelpper.ExecuteDML(query);
        }
        public static void deleteVenue(VenueBL venue)
        {
            string query = $"DELETE FROM venues WHERE venue_id='{venue.VenueID}' AND venue_name='{venue.VenueName}'";
            DataBaseHelpper.ExecuteDML(query);
        }
        //public static void CheckData(VenueBL venue)
        //{
        //    string query = $"SELECT * FROM venues WHERE venue_id='{venue.VenueID}' AND venue_name='{venue.VenueName}'";
        //    DataBaseHelpper.GetDataTable(query);
        //}
        public static void updateVenue(int oldid,string oldname,VenueBL venue)
        {
            string query = $"UPDATE venues SET venue_id='{venue.VenueID}',venue_name='{venue.VenueName}',capacity='{venue.VenueCapacity}',location='{venue.VenueLocation}' WHERE venue_id='{oldid}' AND venue_name='{oldname}'";
            DataBaseHelpper.ExecuteDML(query);
        }
    }
}
