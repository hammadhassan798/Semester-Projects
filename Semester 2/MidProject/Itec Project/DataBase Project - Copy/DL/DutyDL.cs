using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataBase_Project.BL;

namespace DataBase_Project
{
    public class DutyDL
    {
        public static List<DutyBL> GetAll()
        {
            List<DutyBL> duties=new List<DutyBL>();
            string query = "Select * from duties";
            DataTable dt= DataBaseHelpper.GetDataTable(query);
            foreach (DataRow dr in dt.Rows)
            {
                int dutyid=int.Parse(dr["duty_id"].ToString());
                int commitid= int.Parse(dr["committee_id"].ToString());
                string assign = dr["assigned_to"].ToString();
                string des=dr["task_description"].ToString();
                string dead= dr["deadline"].ToString();
                int status = int.Parse(dr["status_id"].ToString());
                DutyBL duty = new DutyBL(dutyid, commitid, assign, des, dead, status);
                duties.Add(duty);


            }
            return duties;
        }
        public static void delteDuty(int id)
        {
            string query = $"delete from duties where duty_id='{id}'";
            DataBaseHelpper.ExecuteDML(query);

        }
        public static void addDuty(DutyBL obj)
        {
            string query = $"insert into duties (duty_id,committee_id,assigned_to,task_description,deadline,status_id) " +
                $"values ('{obj.dutyid}','{obj.committeeid}','{obj.assigned}','{obj.text}','{obj.deadline}','{obj.statusid}')";
            DataBaseHelpper.ExecuteDML(query);
        }
        public static void updateDuty(int oldid, DutyBL obj)
        {
            string query = $"Update duties set duty_id='{obj.dutyid}',committee_id='{obj.committeeid}',assigned_to='{obj.assigned}',task_description='{obj.text}',deadline='{obj.deadline}',status_id='{obj.statusid}' where duty_id='{oldid}'";
            DataBaseHelpper.ExecuteDML(query);
        }
    }
}
