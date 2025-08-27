using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataBase_Project.BL;

namespace DataBase_Project
{
    public class CommitteeMemDL
    {
        public static List<CommitteeMemBL> GetAll()
        { 
          List<CommitteeMemBL> members= new List<CommitteeMemBL>();
            string query = "Select * from committee_members";
            DataTable dt=DataBaseHelpper.GetDataTable(query);
            foreach(DataRow item in dt.Rows)
            {
                int memberid = int.Parse(item["member_id"].ToString());
                int committeeid = int.Parse(item["committee_id"].ToString());
                string name = item["name"].ToString();
                int comroleid = int.Parse(item["role_id"].ToString());
                CommitteeMemBL member = new CommitteeMemBL(committeeid, memberid, name, comroleid);
                members.Add(member);
            }
            return members;

        }
        public static void addcomit(CommitteeMemBL obj)
        {
            string query= $"insert into committee_members (member_id,committee_id,name,role_id) " +
                $"values ('{obj.memberid}','{obj.committeeid}','{obj.name}','{obj.comroleid}')";
            DataBaseHelpper.ExecuteDML(query);
        }
        public static void delcom(int id)
        {
            string query = $"delete from committee_members where member_id='{id}'";
            DataBaseHelpper.ExecuteDML(query);
        }
        public static void update(CommitteeMemBL obj,int id) 
        {
            string query = $"Update committee_members set member_id='{obj.memberid}',committee_id='{obj.committeeid}',name='{obj.name}',role_id='{obj.comroleid}' where member_id='{id}'";
            DataBaseHelpper.ExecuteDML(query);
        }
    }
}
