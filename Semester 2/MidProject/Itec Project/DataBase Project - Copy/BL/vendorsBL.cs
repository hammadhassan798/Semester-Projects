using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase_Project
{
    public class vendorsBL
    {
        public int id { get; set; }
        public string name { get; set; }
        public string contact { get; set; }

        public string service { get; set; }

        public vendorsBL(int id, string name, string contact, string service)
        {
            this.id = id;
            this.name = name;
            this.contact = contact;
            this.service = service;
        }
    }
}
