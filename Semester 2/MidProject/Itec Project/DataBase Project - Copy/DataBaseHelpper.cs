using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using MySql.Data.MySqlClient;

namespace DataBase_Project
{
   public class DataBaseHelpper
    {
        public static string conec = "Server=localhost;Uid=root;Pwd=hammad123;Database=company";

        public static void ExecuteDML(string dml)
        {
            MySqlConnection con = new MySqlConnection(conec);
            con.Open();
            MySqlCommand cmd = new MySqlCommand(dml, con);
            cmd.ExecuteNonQuery();
            con.Close();
        }
        public static DataTable GetDataTable(string sql)
        {
            MySqlConnection con = new MySqlConnection(conec);
            con.Open();
            MySqlCommand cmd = new MySqlCommand(sql, con);
            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            con.Close();
            return dt;
        }

    }
}
