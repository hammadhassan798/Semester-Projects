using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using DataBase_Project.BL;

namespace DataBase_Project
{
   public class UseDL
    {
        public static List<UseBL> GetAll()
        {
            List<UseBL> users = new List<UseBL>();
            string query = "SELECT * FROM users";
            DataTable dt = DataBaseHelpper.GetDataTable(query);
            foreach (DataRow item in dt.Rows)
            {
                int id = int.Parse(item["user_id"].ToString());
                int roleid = int.Parse(item["role_id"].ToString());
                string email = item["email"].ToString();
                string name = item["username"].ToString();
                string password = item["password_hash"].ToString();
                string encryptedPassword = BCrypt.Net.BCrypt.HashPassword(password);
                UseBL user = new UseBL(id, name, email, encryptedPassword, roleid);
                users.Add(user);
            }
            return users;
        }
        public static void adduse(UseBL user)
        {
            string query = $"INSERT INTO users (user_id, username, email, password_hash, role_id) VALUES ({user.id}, '{user.name}', '{user.email}', '{user.password}', {user.roleid})";
            DataBaseHelpper.ExecuteDML(query);
        }
        public static void deleteuse(int id)
        {
            string query = $"DELETE FROM users WHERE user_id = {id}";
            DataBaseHelpper.ExecuteDML(query);
        }
    }
}
