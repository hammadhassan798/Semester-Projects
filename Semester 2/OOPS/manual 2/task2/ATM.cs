using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATM
{
    public class machine
    {
        public float balance = 5000;
        public float deposit(float amount  )

        {
            balance = balance + amount;
            return balance;
        }
        public float withdraw(float amount)
        {
            if (amount > balance)
            {
                return 0;
            }
            else
            {
                 balance= balance - amount;
                return balance;
            }    
        }
        public float value()
        {
            return balance;
        }
    }
}
