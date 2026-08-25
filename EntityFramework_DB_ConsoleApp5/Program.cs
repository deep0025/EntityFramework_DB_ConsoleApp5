using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityFramework_DB_ConsoleApp5
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            //create an instance of the database context
            kumardEntities db = new kumardEntities();
            //get books in alist
            var books = db.Books.ToList();
            Console.WriteLine("Printing books from BookStore database");
            Console.WriteLine($"{"Book ID",-10} {"Title",-50}{"Author",-30}{"Price",-10}{"Quantity",10}");
            Console.WriteLine("----------------------------------------------------------------------------------");

            //call ShowBooks method to display all books in a loop
            foreach (var book in books)
            {
                book.ShowBooks();
            }   
            Console.ReadKey();
        }
    }
}
