using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase_Project
{
    public class PartBL
    {
        public int partid;
        public int itecid;
        public string name;
        public string email;
        public string phone;
        public string institute;
        public int roleid;


        public PartBL(int partid, int itecid, string name, string email, string phone, string institute, int roleid)
        {
            this.partid = partid;
            this.itecid = itecid;
            this.name = name;
            this.email = email;
            this.phone = phone;
            this.institute = institute;
            this.roleid = roleid;
        }
    }
}
