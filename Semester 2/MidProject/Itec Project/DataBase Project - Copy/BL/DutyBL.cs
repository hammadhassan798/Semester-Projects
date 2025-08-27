using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase_Project
{
    public class DutyBL
    {

        public int dutyid { get; set; }
        public int committeeid { get; set; }
        public string assigned{ get; set; }
        public string text { get; set; }
        public string deadline { get; set; }
        public int statusid { get; set; }

        public DutyBL(int dutyid, int committeeid, string assigned, string text, string deadline, int statusid)
        {
            this.dutyid = dutyid;
            this.committeeid = committeeid;
            this.assigned = assigned;
            this.text = text;
            this.deadline = deadline;
            this.statusid = statusid;
        }
    }
}
