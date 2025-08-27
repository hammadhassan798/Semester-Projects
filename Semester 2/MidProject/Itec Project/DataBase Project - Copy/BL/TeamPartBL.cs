using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase_Project
{
    class TeamPartBL
    {
        public int teamid {  get; set; }
        public int partid { get; set; }

        public TeamPartBL(int teamid, int partid)
        {
            this.teamid = teamid;
            this.partid = partid;
        }
    }
}
