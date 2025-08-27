using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using DataBase_Project.BL;

namespace DataBase_Project
{
    public class vendorsDL
    {
        public static List<vendorsBL> GetAll()
        {
            string query = "SELECT * FROM vendors";
            List<vendorsBL> store = new List<vendorsBL>();
            DataTable dt=DataBaseHelpper.GetDataTable(query);
            foreach (DataRow item in dt.Rows)
            {
                int id=int.Parse(item["vendor_id"].ToString());
                string name = item["vendor_name"].ToString();
                string contact = item["contact"].ToString();
                string service = item["service_type"].ToString();
                vendorsBL entity = new vendorsBL(id, name, contact, service);
                store.Add(entity);
            }
            return store;
        }

        public static void addvendors(vendorsBL vendor)
        {
            string query = $"INSERT INTO vendors(vendor_id,vendor_name,contact,service_type) Values('{vendor.id}','{vendor.name}','{vendor.contact}','{vendor.service}')";
            DataBaseHelpper.ExecuteDML(query);
        }
        public static void deletevendors(int id)
        {
            string query = $"DELETE FROM vendors WHERE vendor_id='{id}'";
            DataBaseHelpper.ExecuteDML(query);
        }
        public static void updatevendors(int id,vendorsBL vendor)
        {
            string query = $"UPDATE vendors SET vendor_id='{vendor.id}' ,vendor_name='{vendor.name}',contact='{vendor.contact}',service_type='{vendor.service}'";
            DataBaseHelpper.ExecuteDML(query);
        }

    }
}
