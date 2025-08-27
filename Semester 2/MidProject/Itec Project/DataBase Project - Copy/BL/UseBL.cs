using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase_Project
{
    public class UseBL
    {
        public int id;
        public string name;
        public string email;
        public string password;
        public int roleid;

        public UseBL(int id, string name, string email, string password, int roleid)
        {
            this.id = id;
            this.name = name;
            this.email = email;
            this.password = password;
            this.roleid = roleid;
        }
    }
}
