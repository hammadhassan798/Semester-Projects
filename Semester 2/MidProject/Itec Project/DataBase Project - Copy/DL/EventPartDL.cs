using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase_Project
{
    class EventPartDL
    {
        public static List<EventPartBL> GettAll()
        {
            string query = "Select * from event_participants";
            List<EventPartBL> eventParts = new List<EventPartBL>();
            DataTable dt = DataBaseHelpper.GetDataTable(query);
            foreach (DataRow dr in dt.Rows)
            {
                long regisid = long.Parse(dr["registration_id"].ToString());
                int eventid = int.Parse(dr["event_id"].ToString());
                int partid = int.Parse(dr["participant_id"].ToString());
                int status = int.Parse(dr["payment_status_id"].ToString());
                float fee = float.Parse(dr["fee_amount"].ToString());
                EventPartBL obj = new EventPartBL(regisid, eventid, partid, status, fee);
                eventParts.Add(obj);
            }
            return eventParts;
        }

        public static void deletepart(int id)
        {
            string query = $"delete from event_participants where registration_id='{id}'";
            DataBaseHelpper.ExecuteDML(query);
        }

        public static void addpart(EventPartBL obj)
        {
            string query = $"insert into event_participants(registration_id,event_id,participant_id,payment_status_id,fee_amount) values('{obj.registrationID}','{obj.eventid}','{obj.partId}','{obj.payid}','{obj.fee}')";
            DataBaseHelpper.ExecuteDML(query);
        }
        public static void updatepart(int oldid,EventPartBL obj)
        {
            string query = $"update event_participants set registration_id='{obj.registrationID}',event_id='{obj.eventid}',participant_id='{obj.partId}',payment_status_id='{obj.payid}',fee_amount='{obj.fee}' where registration_id='{oldid}'";
            DataBaseHelpper.ExecuteDML(query);
        }
    }

}
