using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using System.Data.SqlClient;
//using DataBase_Project.BL;

namespace DataBase_Project
{
   public class RoleDL
    {
        public static List<RoleBL> GetAll()
        {
            List<RoleBL> roles=new List<RoleBL>();
            string query = "SELECT * FROM roles";
            DataTable roledt=DataBaseHelpper.GetDataTable(query);
            foreach(DataRow dr in roledt.Rows)
            {
                int id = int.Parse(dr["role_id"].ToString());
                string name = dr["role_name"].ToString();
                RoleBL role = new RoleBL(id, name);
                roles.Add(role);
            }
            return roles;
        }
        public static void addrole(RoleBL rol)
        {
            string query = $"INSERT INTO roles(role_id,role_name) VALUES('{rol.role_id}','{rol.role_name}')";
            DataBaseHelpper.ExecuteDML(query);
        }
        public static void deleterole(RoleBL rol)
        {
            string query = $"Delete from roles where role_id='{rol.role_id}'";
            DataBaseHelpper.ExecuteDML(query);
        }
        public static void updaterole(int oldid,string oldname, RoleBL role)
        {
            string query = $"UPDATE roles SET role_id='{role.role_id}',role_name='{role.role_name}' WHERE role_id='{oldid}'";
            DataBaseHelpper.ExecuteDML(query);
        }
    }
}
