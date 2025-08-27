using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Video
{
    internal class product
    {
        public List<int> productID=new List<int>();
        public List<string> productName=new List<string>();
        public List<int> price=new List<int>();
        public List<int> quantity=new List<int>;
        public int count = 0;

        public void viewProducts()
        {
            foreach(string produc in productName)
            {
            Console.WriteLine(productName);
            }
        }
        public void addProduct(string newprod,int id,int pri,int quan)
        {
            productName[count] = newprod;
            productID[count] = id;
            price[count]=pri;
            quantity[count] = quan;
            count++;
        }
        public void removeProduct(string name)
        {
            int val = -1;
            foreach (string produc in productName)
            {
                val++;
                if (produc == name)
                {
                    productName.RemoveAt(val);
                    price.RemoveAt(val);
                    quantity.RemoveAt(val);
                    productID.RemoveAt(val);
                    break;
                }
            }
        }   


    }
}
