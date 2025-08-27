using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UAMS.BL;
using UAMS.DL;

namespace UAMS.UI
{
    public class SubjectUI
    {
      
        public void enterCredentials()
        {
            Console.Write("Enter subject code");
            string sCode = Console.ReadLine();
            Console.Write("Enter subject credithour");
            int shour = int.Parse(Console.ReadLine());
            Console.Write("Enter subject Type");
            string sType = Console.ReadLine();
            Console.Write("Enter subject fee");
            int sfee = int.Parse(Console.ReadLine());
            SubjectBL sub = new SubjectBL(sCode, shour, sType, sfee);
            SubjectDL.storesub(sub);
        }
        public void showSubjects()
        {
            
            foreach(SubjectBL subject in SubjectDL.subList)
            {
                Console.WriteLine($"Subject Name: {subject.subjectType}, Code: {subject.code}");
            }
        }
       
    }
}
