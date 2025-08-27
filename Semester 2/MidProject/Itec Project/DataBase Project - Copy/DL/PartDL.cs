using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;



namespace DataBase_Project
{
   public class PartDL
    {
        public static List<PartBL> GetAll()
        {
            List<PartBL> parts = new List<PartBL>();
            string query = "SELECT * FROM participants";
            DataTable table = DataBaseHelpper.GetDataTable(query);
            foreach (DataRow items in table.Rows)
            {
                int partid = int.Parse(items["participant_id"].ToString());
                int itecid = int.Parse(items["itec_id"].ToString());
                string name = items["name"].ToString();
                string email = items["email"].ToString();
                string phone = items["contact"].ToString();
                string institute = items["institute"].ToString();
                int roleid = int.Parse(items["role_id"].ToString());
                PartBL part = new PartBL(partid, itecid, name, email, phone, institute, roleid);
                parts.Add(part);
            }
            return parts;
        }
        public static void AddPart(PartBL part)
        {
            string query = $"INSERT INTO participants (participant_id,itec_id, name, email, contact, institute, role_id) VALUES ('{part.partid}','{part.itecid}', '{part.name}', '{part.email}', '{part.phone}', '{part.institute}', {part.roleid})";
            DataBaseHelpper.ExecuteDML(query);
        }
        public static void DeletePart(int partid)
        {
            string query = $"DELETE FROM participants WHERE participant_id = {partid}";
            DataBaseHelpper.ExecuteDML(query);
        }
        public static void UpdatePart(int oldid, PartBL part)
        {
            string query = $"UPDATE participants SET participant_id='{part.partid}', itec_id='{part.itecid}', name='{part.name}', email='{part.email}', contact='{part.phone}', institute='{part.institute}', role_id={part.roleid} WHERE participant_id = '{oldid}'";
            DataBaseHelpper.ExecuteDML(query);
        }
    }
}
