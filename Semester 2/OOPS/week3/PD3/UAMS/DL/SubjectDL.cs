using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UAMS.BL;

namespace UAMS.DL
{
   public class SubjectDL
    {
        public static List<BL.SubjectBL> subList = new List<BL.SubjectBL>();

        public static void storesub(SubjectBL obj)
        {
            subList.Add(obj);
        }

    }
}
