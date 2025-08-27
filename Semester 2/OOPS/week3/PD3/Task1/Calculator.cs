using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace Task1
{
    class Calculator
    {
        public double number1;
        public double number2;
       
        public Calculator(double num1,double num2)
        {
            number1 = num1;
            number2 = num2;
        }
        public double Multiply()
        {
           double result = number1 * number2;
           return result;
        }
        public double Divide()
        {
            double result=0.0f;
            if(number2!=0.0)
            {
                result=number1 / number2;
            }
            return result;
        }
        public double subtraction()
        {
            double result = 0.0f;
            result = number1 - number2;
            return result;
        }
        public double addition()
        {
            double result = number1 + number2;
            return result;
        }
        public void changeCode(double n1,double n2)
        {
            number1 = n1;
            number2 = n2;
        }
        public double squareRoot(double n)
        {
            double res = Math.Sqrt(n);
            return res;
        }
        public double expo(double n)
        {
            double res = Math.Exp(n);
            return res;
        }
        public double loga(double n)
        {

            double res=0.0D;
            if(n>=0)
            {
              res = Math.Log(n);

            }
            return res;
        }
        public double trigonoFunction(double n,int o)
        {
            double res1 = 0.0D;
            if(o==1)
            {
            res1 = Math.Sin(n);

            }
            if(o==2)
            {
            res1 = Math.Cos(n);

            }
            if(o==3)
            {
            res1 = Math.Tan(n);

            }
            return res1;
        }
    }
}
