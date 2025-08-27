using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase_Project
{
    public class CommitteBL
    {
        public int commiteID;
        public string committeeName;
        public int itecid;

        public CommitteBL(int commiteID, string committeeName, int itecid)
        {
            this.commiteID = commiteID;
            this.committeeName = committeeName;
            this.itecid = itecid;
        }
    }
}
