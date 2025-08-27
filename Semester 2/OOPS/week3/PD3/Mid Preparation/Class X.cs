using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mid_Preparation
{
    public class X
    {
        public int val;

        public X(int v)
        {
            val = v;
        }

        public X(X obj)
        {
            val = obj.val + 1;
        }
    }
}
