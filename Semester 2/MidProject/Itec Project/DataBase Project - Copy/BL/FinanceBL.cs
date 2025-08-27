using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Google.Protobuf.WellKnownTypes;

namespace DataBase_Project
{
    class FinanceBL
    {

        public int transid { get; set; }
        public int itecid { get; set; }
        public int eventid { get; set; }
        public int typeid { get; set; }
        public float amount { get; set; }
        public string entitytype { get; set; }
        public int entityid { get; set; }
        public string toEntity { get; set; }
        public int toEntityid { get; set; }
        public string description { get; set; }
        public string date { get; set; }

        public FinanceBL(int transid, int itecid, int eventid, int typeid, float amount, 
            string entitytype, int entityid, string toEntity, int toEntityid, string description, string date)
        {
            this.transid = transid;
            this.itecid = itecid;
            this.eventid = eventid;
            this.typeid = typeid;
            this.amount = amount;
            this.entitytype = entitytype;
            this.entityid = entityid;
            this.toEntity = toEntity;
            this.toEntityid = toEntityid;
            this.description = description;
            this.date = date;

        }

        public FinanceBL(int oldtrns)
        {
            this.transid = oldtrns;
        }
    }
}
