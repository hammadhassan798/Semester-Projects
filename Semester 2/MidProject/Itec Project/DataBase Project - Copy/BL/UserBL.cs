using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Xml.Linq;
namespace DataBase_Project
{
   public class User
    {
        public int id=0;
        public string name="abc";
        public string email="abc";
        public string password="hel";
        public int roleID=0;
        public User(int id,string name, string email, string password,int roleID)
        {
            this.id = id;
            this.name = name;
            this.email = email;
            this.password = password;
            this.roleID = roleID;
        }

    }
}
