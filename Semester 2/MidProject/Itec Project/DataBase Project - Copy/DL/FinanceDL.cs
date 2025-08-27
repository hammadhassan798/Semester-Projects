using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Data;
using System.Threading.Tasks;

namespace DataBase_Project
{
    class FinanceDL
    {
        public static List<FinanceBL> GetAll()
        {
            List<FinanceBL> finances = new List<FinanceBL>();
            string query = "Select * from finances";
            DataTable dt = DataBaseHelpper.GetDataTable(query);
            foreach (DataRow item in dt.Rows)
            {
                int transid = int.Parse(item["transaction_id"].ToString());
                int itecid = int.Parse(item["itec_id"].ToString());
                int eventid = int.Parse(item["event_id"].ToString());
                int typid = int.Parse(item["type_id"].ToString());
                float amount = float.Parse(item["amount"].ToString());
                string entitytype = item["from_entity_type"].ToString();
                int entityid = int.Parse(item["from_entity_id"].ToString());
                string toEntity = item["to_entity_type"].ToString();
                int toEntityid = int.Parse(item["to_entity_id"].ToString());
                string description = item["description"].ToString();
                string date = (item["date_recorded"].ToString());
                FinanceBL obj = new FinanceBL(transid, itecid, eventid, typid, amount,
                    entitytype, entityid, toEntity, toEntityid, description, date);
                finances.Add(obj);

            }
            return finances;
        }
        public static void DeleteFin(int transid)
        {
            string query = $"delete from finances where transaction_id='{transid}'";
            DataBaseHelpper.ExecuteDML(query);

        }
        public static void AddFin(FinanceBL obj)
        {
            string query = $"insert into finances(transaction_id,itec_id,event_id,type_id,amount,from_entity_type,from_entity_id,to_entity_type,to_entity_id,description,date_recorded) values" +
                $"('{obj.transid}','{obj.itecid}','{obj.eventid}','{obj.typeid}','{obj.amount}','{obj.entitytype}','{obj.entityid}','{obj.toEntity}','{obj.toEntityid}','{obj.description}','{obj.date}')";
            DataBaseHelpper.ExecuteDML(query);
        }

        public static void UpdateFin(int oldid, FinanceBL obj)
        {
            string query = $"update finances set transaction_id='{obj.transid}',itec_id='{obj.itecid}',event_id='{obj.eventid}',type_id='{obj.typeid}',amount='{obj.amount}',from_entity_type='{obj.entitytype}',from_entity_id='{obj.entityid}',to_entity_type='{obj.toEntity}',to_entity_id='{obj.toEntityid}',description='{obj.description}',date_recorded='{obj.date}' where transaction_id='{oldid}'";
            DataBaseHelpper.ExecuteDML(query);
        }

    }
}
