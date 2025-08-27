using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase_Project
{
    public class RoleBL
    {
        public int role_id {  get; set; }
        public string role_name {  get; set; }

        public RoleBL(int roleid, string rolename)
        {
            this.role_id = roleid;
            this.role_name = rolename;
        }
    }
}
