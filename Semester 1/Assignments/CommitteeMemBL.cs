using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase_Project
{
    public class CommitteeMemBL
    {
        public int committeeid;
        public int memberid;
        public string name;
        public int comroleid;

        public CommitteeMemBL(int committeeid, int memberid, string name, int comroleid)
        {
            this.committeeid = committeeid;
            this.memberid = memberid;
            this.name = name;
            this.comroleid = comroleid;
        }
    }
}
