using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mid_Preparation
{        
       public class Y
        {
            public X x1, x2;

            public Y(int v)
            {
                x1 = new X(v);
                x2 = x1;
            }

            public Y(Y obj)
            {
                x1 = new X(obj.x1);
                x2 = obj.x2;
            }
        }

       

    
}
