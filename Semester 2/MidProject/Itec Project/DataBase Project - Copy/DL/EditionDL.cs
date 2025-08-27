using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DataBase_Project
{
    public class EditionDL
    {
        public static List<EditionBL> GetAll()
        {
            List<EditionBL> editions = new List<EditionBL>();
            string query = "SELECT * FROM itec_editions";
            DataTable table=DataBaseHelpper.GetDataTable(query);
            foreach(DataRow itmes in table.Rows)
            {
                int id= int.Parse(itmes["itec_id"].ToString());
                int year = int.Parse(itmes["year"].ToString());
                string theme = itmes["theme"].ToString();
                string description = itmes["description"].ToString();
                EditionBL edition = new EditionBL(id, year, theme, description);
                editions.Add(edition);
            }
            return editions;
        }
        public static void AddEdition(EditionBL edition)
        {
            string query = $"INSERT INTO itec_editions (itec_id, year, theme, description) VALUES ({edition.id}, {edition.year}, '{edition.theme}', '{edition.description}')";
            DataBaseHelpper.ExecuteDML(query);
        }
        public static void DeleteEdition(int id)
        {
            string query = $"DELETE FROM itec_editions WHERE itec_id = {id}";
            DataBaseHelpper.ExecuteDML(query);
        }

        public static void UpdateEdition(EditionBL edition,int oldid)
        {
            string query = $"UPDATE itec_editions SET itec_id='{edition.id}', year = '{edition.year}', theme = '{edition.theme}', description = '{edition.description}' WHERE itec_id = '{oldid}'";
            DataBaseHelpper.ExecuteDML(query);
        }
    }
}
