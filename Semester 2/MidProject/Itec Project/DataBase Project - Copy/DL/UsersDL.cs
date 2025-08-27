using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using MySql.Data.MySqlClient;
using Microsoft.VisualBasic.ApplicationServices;
//using DataBase_Project.BL;

namespace DataBase_Project
{
    public class UsersDL
    {
        public static List<User> GetAll()
        {
            List<User> store= new List<User>();
            string query = "Select * From users";
            DataTable dtUsers = DataBaseHelpper.GetDataTable(query);
            foreach(DataRow dr in dtUsers.Rows)
            {
                int id = int.Parse(dr["user_id"].ToString());
                string name = dr["username"].ToString();
                string email = dr["email"].ToString();
                string password = dr["password_hash"].ToString();
                int roleID = int.Parse(dr["role_id"].ToString());
                
                User user = new User(id, name, email, password,roleID);
                store.Add(user);
            }
            return store;
        }
        public static void AddUser(User user)
        {
            string query = $"INSERT INTO users (user_id,username, email, password_hash,role_id) " +
                           $"VALUES ('{user.id}','{user.name}', '{user.email}', '{user.password}','{user.roleID}')";
            DataBaseHelpper.ExecuteDML(query);
        }
        public static User FindUser(string email, string password,int roleid)
        {
            string query = $"SELECT * FROM users WHERE email='{email}' And role_id='{roleid}'";
            DataTable dt = DataBaseHelpper.GetDataTable(query);
            User user = null;
            if (dt.Rows.Count > 0)
            {
                DataRow dr = dt.Rows[0];
                int id = int.Parse(dr["user_id"].ToString());
                string name = dr["username"].ToString();
                int roleID = int.Parse(dr["role_id"].ToString());
                string storedhash = dr["password_hash"].ToString();

                if(BCrypt.Net.BCrypt.Verify(password,storedhash))
                {
                    user = new User(id, name, email, password, roleID);
                }
            }
            return user;

        }



    }

}
