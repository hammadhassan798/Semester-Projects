using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase_Project
{
   public class TeamBL
    {
        public int oldteamid { get; set; }
        public string oldteamname { get; set; }
        public int oldeventid { get; set; }

        public TeamBL(int oldteamid, string oldteamname, int oldeventid)
        {
            this.oldteamid = oldteamid;
            this.oldteamname = oldteamname;
            this.oldeventid = oldeventid;
        }

    }
}
