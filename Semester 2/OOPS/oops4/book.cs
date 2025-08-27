using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace oops4
{
    public class book
    {
        public string tittle;
        public List<string> author=new List<string>();
        public string publisher;
        public int ISBN;
        public float price;
        public int stock;
        public string year;
       
        public void showTitle()
        {
            Console.WriteLine(tittle);
        }
        public void setTittle(string newtittle)
        {

            tittle = newtittle;
            
        }
        public bool CheckTitle(string newtitle)
        {
            bool state=false;
            if(newtitle ==tittle)
            {
                state= true;
            }
            else
            {
                state = true;
            }
            return state;

        }
        public void checkStocks()
        {
            Console.WriteLine("Your existing stocks are :{0} ", stock);
        }
        public void setStocks(int sto)
        {
            stock = sto;
        }
        public void checkPublisher()
        {
            Console.WriteLine("Your existing publisher : {0}", publisher);
        }
        public void setpublisher(string pub)
        {
            publisher = pub;
        }
        public void checkISBN()
        {
            Console.WriteLine("Your existing ISBM are :{0} ", ISBN);
        }
        public void setISBN(int isb)
        {
            ISBN = isb;
        }
        public void checkprice()
        {
            Console.WriteLine("Your book price  are :{0} ", price);
        }
        public void setPrice(float pric)
        {
            price = pric;
        }
        public void checkauthor()
        {
            Console.WriteLine("Your existing name are : ");
            foreach (string name in author)
            {
                Console.WriteLine(name);
            }
        }
        public void setAuthor(string aut)
        {
            author.Add(aut);
        }
        
    }
    

}
