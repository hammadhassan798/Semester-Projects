using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataBase_Project.BL;

namespace DataBase_Project.DL
{
    public class SponsorDL
    {
        public static List<SponsorBL> GetAll()
        {
            List<SponsorBL> sponsors = new List<SponsorBL>();
            string query = "Select * From sponsors";
            DataTable reader = DataBaseHelpper.GetDataTable(query);
            foreach (DataRow dr in reader.Rows)
            {
                int id = int.Parse(dr["sponsor_id"].ToString());
                string name = dr["sponsor_name"].ToString();
                string contact = dr["contact"].ToString();
                SponsorBL sponsor = new SponsorBL(id, name, contact);
                sponsors.Add(sponsor);
            }
            return sponsors;
        }

        public static void AddSponsor(SponsorBL sponsor)
        {
            string query = $"Insert into sponsors(sponsor_id,sponsor_name,contact) values('{sponsor.id}','{sponsor.name}','{sponsor.contact}')";
            DataBaseHelpper.ExecuteDML(query);
        }
        public static void deletesponsor(int id)
        {
            string query = $"Delete from sponsors where sponsor_id = '{id}'";
            DataBaseHelpper.ExecuteDML(query);
        }
        public static void updatesponsor(int old, SponsorBL sponsor)
        {
            string query = $"Update sponsors set sponsor_id = '{sponsor.id}',sponsor_name = '{sponsor.name}',contact = '{sponsor.contact}' where sponsor_id = '{old}'";
            DataBaseHelpper.ExecuteDML(query);
        }
    }

}
