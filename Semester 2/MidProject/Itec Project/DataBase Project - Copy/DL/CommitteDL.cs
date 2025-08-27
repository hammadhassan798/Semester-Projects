using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;

namespace DataBase_Project
{
    public class CommitteDL
    {
        public static List<CommitteBL> GetAll()
        {
            List<CommitteBL> store = new List<CommitteBL>();
            string query = "Select * From committees";
            DataTable dtCommitte = DataBaseHelpper.GetDataTable(query);

            foreach (DataRow dr in dtCommitte.Rows)
            {
                int id = int.Parse(dr["committee_id"].ToString());
                int itecid=int.Parse(dr["itec_id"].ToString());
                string name = dr["committee_name"].ToString();
                CommitteBL committe = new CommitteBL(id, name,itecid);
                store.Add(committe);
            }
            return store;
        }  
        public static void AddCommitte(CommitteBL committe)
        {
            string query = $"INSERT INTO committees (committee_id,itec_id,committee_name) " +
                           $"VALUES ('{committe.commiteID}','{committe.itecid}','{committe.committeeName}')";
            DataBaseHelpper.ExecuteDML(query);
        }
        public static void deleteCommitte(int id,string namme)
        {
            string query = $"DELETE FROM committees WHERE committee_id='{id}' AND committee_name='{namme}'";
            DataBaseHelpper.ExecuteDML(query);
        }
        public static void updatecommitte(CommitteBL committe,int oldid)
        {
            string query = $"UPDATE committees SET committee_name='{committe.committeeName}',committee_id='{committe.commiteID}' WHERE committee_id='{oldid}'";
            DataBaseHelpper.ExecuteDML(query);

        }
    }
}
