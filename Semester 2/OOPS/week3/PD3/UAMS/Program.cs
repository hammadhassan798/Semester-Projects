using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UAMS.UI;
using UAMS.BL;
using UAMS.DL;
namespace UAMS
{
    class Program
    {
        static void Main(string[] args)
        {
            SubjectUI ui = new SubjectUI();
            ui.enterCredentials();
            ui.showSubjects();
        }
    }
}
