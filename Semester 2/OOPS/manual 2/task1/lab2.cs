using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab2
{
    public class transaction
    {
        public string transactionId;
        public string productName;
        public int amount;
        public string date;
        public transaction()
        {

        }
    public transaction(transaction copy)
        {
            transactionId=copy.transactionId;
            productName=copy.productName;
            amount = copy.amount;
            date = copy.date;

    }
    }
   
}
