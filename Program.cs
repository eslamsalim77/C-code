using System;
using System.Text;

namespace ConsoleApp
{
    internal class Program
    {
        static void Main(string[] args)
        {   
            
            #region Questions


            // Q1
            // create object from Book class

            Book myBook = new Book();
            myBook.Title = "C# Basics";
            myBook.Pages = 464;

            object book = myBook;

            Console.WriteLine(book);

            // Q2
            // object methods
            Console.WriteLine(book.ToString());
            Console.WriteLine(book.Equals(book));
            Console.WriteLine(book.GetHashCode());
            Console.WriteLine(book.GetType());

            // Q3
         
            int pages = 464;
            Console.WriteLine(pages);

            // exception handling
            try
            {
                int result = 0; // 10 / 0 >>>>>> call error line and cannot divide by zero
                Console.WriteLine(result);
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Cannot divide by zero");
            }
            finally
            {
                Console.WriteLine("Done");
            }

            int bookPages = 300;
            double pagesDouble = bookPages;
            Console.WriteLine(pagesDouble);

            // Q4
            double price = 49.99;
            int newPrice = (int)price;
            Console.WriteLine(newPrice);

            // Q5
            string pagesText = "464";
            int pagesNumber = Convert.ToInt32(pagesText);
            Console.WriteLine(pagesNumber);

            // Q6
            // Parse
            string yearText = "2023";
            int year = int.Parse(yearText);
            Console.WriteLine(year);

            string badText = "abc";

            if (int.TryParse(badText, out int number))
            {
                Console.WriteLine(number);
            }
            else
            {
                Console.WriteLine("Invalid number");
            }

            // Q7
            int totalPages = 464;
            string pagesString = totalPages.ToString();

            Console.WriteLine(pagesString);

            Console.WriteLine(pagesString.GetType());

            #endregion
        }
    }

    class Book
    {
        public string Title { get; set; }
        public int Pages { get; set; }
    }
}