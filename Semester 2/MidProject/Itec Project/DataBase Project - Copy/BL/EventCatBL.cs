using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase_Project
{
    class EventCatBL
    {
        public int event_Category_ID { get;set;}
        public string event_Category_Name { get;set;}

        public EventCatBL(int event_Category_ID, string event_Category_Name)
        {
            this.event_Category_ID = event_Category_ID;
            this.event_Category_Name = event_Category_Name;
        }
    }
}
