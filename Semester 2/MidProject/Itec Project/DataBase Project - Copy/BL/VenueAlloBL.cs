using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase_Project
{
    public class VenueAlloBL
    {
        public int id { get; set; }
        public int eventid { get; set; }
        public int venueid { get; set; }
        public string date { get; set; }
        public string time { get; set; }
        public VenueAlloBL(int id, int eventid, int venueid, string date, string time)
        {
            this.id = id;
            this.eventid = eventid;
            this.venueid = venueid;
            this.date = date;
            this.time = time;
        }
    }
}
