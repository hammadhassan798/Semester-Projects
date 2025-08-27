using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase_Project
{
    public class VenueBL
    {
        public int VenueID;
        public string VenueName;
        public string VenueLocation;
        public int VenueCapacity;
        public VenueBL(int venueID, string venueName, int venueCapacity, string venueLocation)
        {
            VenueID = venueID;
            VenueName = venueName;
            VenueLocation = venueLocation;
            VenueCapacity = venueCapacity;
        }
    }
}
