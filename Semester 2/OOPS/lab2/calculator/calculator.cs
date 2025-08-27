using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace calculator
{
    public class calculator
    {

        public float number1;
        public float number2;
        public calculator(float x, float y)
            {
              number1= x;
              number2= y;
            
            }
        public calculator()
        {

        }

        public float add(float x, float y)
        {
            return x + y;
        }
        public float subtract(float x, float y)
        {
            return x - y;
        }
        public float multiply(float x, float y)
        {
            return x * y;
        }
        public float division(float x, float y)
        {
            return x / y;
        }
    }
}
