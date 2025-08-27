using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oops4
{
    internal class Member
    {
        public string name;
        public int id;
        public List<book> booksBought=new List<book>();
        public int booksCount;
        public int numberofbought;
        public float moneybank;
        public float Remainmoney;

        public void modifyName(string name1)
        {
            if(name==name1)
            {
                Console.WriteLine("Enter new name : ");
                string newname=Console.ReadLine();
                name= newname;
                Console.WriteLine("Press key to enter");
                Console.ReadKey();
            }
            else
            {

                Console.WriteLine("Not matching with the existing name ");
            }
        }
        public void showName()
        {
            Console.WriteLine(name);
        }
        public void showBook()
        {
            int value=0;
            foreach(string bo in books)
            {
                Console.WriteLine(bo);
                value++;
            }
            booksCount = value;
        }
        public void updateBook(int id)
        {
            int value = -1;
            foreach (string bo in books)
            {
                
                value++;
                if(value==id)
                {
                    Console.WriteLine("Your old book : "+bo);
                    Console.Write("Enter new name : ");
                    string temp = Console.ReadLine();
                    books[value] = temp;
                    break;
                }
            }
        }
        public void showBought()
        {
            Console.WriteLine(numberofbought);
        }
       
    }
}
