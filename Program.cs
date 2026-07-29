
namespace ConsoleApp
{
    internal class Program
    {
             static void Main(string[] args)
        {
            // q1
                Console.WriteLine("q1");


            int pages = 464; 
            bool isAvailable = true;

            if(pages > 300 && isAvailable)
            {
                Console.WriteLine("You can borrow this book");
            }

           // ================== end q1 ==================

           // q2
            Console.WriteLine("q2");

           string title = "Refactoring";

           switch(title)
           {
                case "Refactoring":
                    Console.WriteLine("Nice pick!");
                    break;
                case "Clean Code":
                    Console.WriteLine("Great choice!");
                    break;
                default:
                    Console.WriteLine("Never heard of it");
                    break;
           }
           // ================== end q2 ==================

           // q3
           Console.WriteLine("q3");
           // int pages = 464;

            string sizeLabel = pages > 300 ? "Long Book" : "Short Book";

            Console.WriteLine(sizeLabel);

           // ================== end q3 ==================

           // q4
              Console.WriteLine("q4");
           string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

           for(int i = 0; i < books.Length; i++)
           {
                Console.WriteLine($" {i + 1}. {books[i]}.");
           }

            // ================== end q4 ==================

            // q5
            Console.WriteLine("q5");
            int q5I = 0;
            while (q5I < books.Length)
            {
             Console.WriteLine($" {q5I + 1}. {books[q5I]}.");

             q5I++;
            }

            // ================== end q5 ==================

            // q6
            Console.WriteLine("q6");
            int q6I = 0;
            do
            {
            Console.WriteLine("Checking book...");
            q6I++;
            } while (q6I < 3);
            // ================== end q6 ==================

            // q7
            Console.WriteLine("q7");
            foreach (string book in books)
            {
                Console.WriteLine(book);
            }
            // ================== end q7 ==================

            // q8
            Console.WriteLine("q8");
            for (int i = 0; i < books.Length; i++)
            {

               Console.WriteLine(books[i]);

                if (books[i] == "Refactoring") break;
                
            }

            // ================== end q8 ==================

            // q9
            Console.WriteLine("q9");

            foreach (string book in books)
            {
                if (book == "The Pragmatic Programmer") continue;

                Console.WriteLine(book);
            }

            // ================== end q9 ==================

            // q10
            Console.WriteLine("q10");

            PrintFirstBook();

            // ================== end q10 ==================






        }

       static void PrintFirstBook()
            {
             string[] books = { "Clean Code", "The Pragmatic Programmer", "Refactoring" };

             if (books.Length == 0)
             {
                return;
             }

             Console.WriteLine(books[0]);
    }
    
    }

}