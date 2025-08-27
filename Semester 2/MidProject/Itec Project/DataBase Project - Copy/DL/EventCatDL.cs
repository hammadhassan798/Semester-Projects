using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using DataBase_Project.BL;

namespace DataBase_Project
{
    class EventCatDL
    {
        public static List<EventCatBL> GetAll()
        {
            List<EventCatBL > list = new List<EventCatBL>();
            string query = "Select * From event_categories";
            DataTable dt=DataBaseHelpper.GetDataTable(query);
            foreach (DataRow dr in dt.Rows)
            {
                int id = int.Parse(dr["event_category_id"].ToString());
                string name= dr["category_name"].ToString();

                EventCatBL obj=new EventCatBL(id,name);
                list.Add(obj);
            }
            return list;
        }
        public static void Deleteevent(int id)
        {
            string query = $"Delete from event_categories where event_category_id='{id}'";
            DataBaseHelpper.ExecuteDML(query);
        }
        public static void uodate(int old, EventCatBL obj)
        {
            string query = $"UPDATE event_categories SET event_category_id='{obj.event_Category_ID}', category_name='{obj.event_Category_Name}', WHERE event_category_id = '{old}'";
            DataBaseHelpper.ExecuteDML(query);
        }
        public static void addeventcat(EventCatBL obj)
        {
            string query = $"Insert into event_categories (event_categories_id,event_name) values('{obj.event_Category_ID}','{obj.event_Category_Name}')";
            DataBaseHelpper.ExecuteDML(query);
        }
    }
}
