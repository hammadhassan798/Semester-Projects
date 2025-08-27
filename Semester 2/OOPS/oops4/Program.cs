using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;

namespace oops4
{
    internal class Program
    {
        static book addBook()
        {
            book temp=new book();
            Console.WriteLine("Enter book tittle : ");
            temp.tittle=Console.ReadLine();
            Console.WriteLine("Enter numbers of author : ");
            int n=int.Parse(Console.ReadLine());
            for(int i = 0;i<n;i++)
            {
                Console.WriteLine("Enter {0} author name",i);
                string au=Console.ReadLine();
                temp.author.Add(au);
            }
            Console.WriteLine("Enter the name of publisher : ");
            temp.publisher=Console.ReadLine();
            Console.WriteLine("Enter number of ISBN : ");
            temp.ISBN=int.Parse(Console.ReadLine());
            Console.WriteLine("Enter price of the book : ");
            temp.price=int.Parse(Console.ReadLine());
            Console.WriteLine("Enter the stcok of the book : ");
            temp.stock=int.Parse(Console.ReadLine());
            Console.WriteLine("Enter the year of publishihng ");
            temp.year=Console.ReadLine();
            return temp;
        }
        static void SearchBook(book[] sm,int bookindx)
        {
            Console.WriteLine("Enter your required book name : ");
            string title=Console.ReadLine();
            for(int i = 0;i<bookindx;i++)
            {
                if (sm[i].CheckTitle(title))
                {
                    sm[i].checkISBN();
                    Console.WriteLine(sm[i].year);
                    sm[i].showTitle();                    
                    sm[i].checkPublisher();
                    sm[i].checkprice();
                    sm[i].checkStocks();
                    sm[i].checkauthor();
                    Console.WriteLine("Press any   key");
                    Console.Read();
                    break;
                }
            }

        }
        static void searchISBN(book[] sm,int bookindx )
        {
            Console.WriteLine("Enter your required book isbn : ");
            int isbn =int.Parse( Console.ReadLine());
            for (int i = 0; i < bookindx; i++)
            {
                if (sm[i].ISBN == isbn)
                {
                    sm[i].checkISBN();
                    Console.WriteLine("Date of publishing : "+sm[i].year);
                    sm[i].showTitle();
                    sm[i].checkPublisher();
                    sm[i].checkprice();
                    sm[i].checkStocks();
                    sm[i].checkauthor();
                    Console.WriteLine("Press any key");
                    Console.Read();
                    break;
                }
            }
        }
        static void updatecopy(book[] sm,int bookindx)
        {
            Console.WriteLine("Enter your required book tittle : ");
            string title = Console.ReadLine();
            for (int i = 0; i < bookindx; i++)
            {
                if (sm[i].tittle == title)
                {
       
                     sm[i].showTitle();
                    
                     sm[i].checkStocks();
                    
                    Console.WriteLine("Enter the number of copies : ");
                    int copy=int.Parse(Console.ReadLine());
                    sm[i].stock = copy;
                    Console.WriteLine("Press any key ");
                    Console.Read();
                }
            }

        }

        static string menu()
        {
            Console.WriteLine("----Main Menu----");
            Console.WriteLine("1. Add a Book");
            Console.WriteLine("2. Search Book by Title");
            Console.WriteLine("3. Search Book by ISBN");
            Console.WriteLine("4. Update no of Copies of a Book");
            String option =Console.ReadLine();
            return option;
        }
        static void Main(string[] args)
        {
            Member[] mem=new Member[2];
            string op = "0";















            //book[] sm=new book[100];
            //int bookindx = 0;
            //string op="0";
            //while(op !="5")
            //{
            //    Console.Clear();
            //    op = menu();
            //    if (op=="1")
            //    {
            //        sm[bookindx] = addBook();
            //        bookindx++;
            //    }
            //    if(op=="2")
            //    {
            //        SearchBook(sm, bookindx);
            //    }
            //    if(op=="3")
            //    {
            //        searchISBN(sm, bookindx);
            //    }
            //    if(op=="4") 
            //        {
            //            updatecopy(sm, bookindx);
            //        }

            //}


        }
    }
}
