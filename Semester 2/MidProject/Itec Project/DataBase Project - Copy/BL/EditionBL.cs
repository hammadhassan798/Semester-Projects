using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataBase_Project
{
    public class EditionBL
    {
        public int id;
        public int year;
        public string theme;
        public string description;

        public EditionBL(int id, int year, string theme, string description)
        {
            this.id = id;
            this.year = year;
            this.theme = theme;
            this.description = description;
        }
    }
}
