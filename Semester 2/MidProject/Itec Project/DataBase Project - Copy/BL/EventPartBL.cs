using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase_Project
{
    class EventPartBL
    {

        public long registrationID { get; set; }
        public int eventid { get; set; }
        public int partId{ get; set; }
        public int payid{ get; set; }
        public float fee{ get; set; }

        public EventPartBL(long registrationID, int eventid, int partId, int payid, float fee)
        {
            this.registrationID = registrationID;
            this.eventid = eventid;
            this.partId = partId;
            this.payid = payid;
            this.fee = fee;
        }
    }
}
