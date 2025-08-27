using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab2
{
    internal class Program
    {

        static void Main(string[] args)
        {
            transaction data = new transaction();
            data.transactionId = "12";
            data.productName = "soap";
            data.amount = 400;
            data.date = "23 January 2025";
            transaction data2 = new transaction(data);
            data2.productName = "hammad";
            Console.WriteLine(data2.productName);
            Console.WriteLine(data.transactionId);
            Console.WriteLine(data.date);
            Console.WriteLine(data.amount);



        }
    }
}
