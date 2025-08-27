using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase_Project
{
    public class EventMgBL
    {
        public int EventId;
        public int CommitteId;
        public int VenueId;
        public int EventCatoryId;
        public int ItecId;
        public string EventName;
        public string Description;
        public string EventDate;

        public EventMgBL(int eventId, int committeId, int venueId, int eventCatoryId, 
            int itecId, string eventName, string description, string eventDate)
        {
            EventId = eventId;
            CommitteId = committeId;
            VenueId = venueId;
            EventCatoryId = eventCatoryId;
            ItecId = itecId;
            EventName = eventName;
            Description = description;
            EventDate = eventDate;
        }
    }
}
