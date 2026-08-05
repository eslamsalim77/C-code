using System.Text;

namespace ConsoleApp
{
    internal class Program
    {
             static void Main(string[] args)
        {
            // assignment 4
            // part4
            // q8
            int? pages = null;

            Console.WriteLine("Pages: " + (pages ?? 0));

            Console.WriteLine("--------------------------------");

            // q9
            string? author = null;

            Console.WriteLine("Author Length: " + author?.Length);

            Console.WriteLine("--------------------------------");

            // q10
            PrintWelcomeMessage();

            Console.WriteLine("--------------------------------");

            // q11
            PrintBookTitle("Clean Code");

            Console.WriteLine("--------------------------------");





        // assignment 5 
         Book book = new Book();

        //q1

            // Compile time Error
            // Console.WriteLine(book.password);
            // Because it is a private variable, it cannot be used outside its own class

        //q2
          Console.WriteLine(book.copiesInStock);

          Console.WriteLine("----------------");  

        //q3
            book.Title = "Clean Code";
            Console.WriteLine(book.Title);

            Console.WriteLine("----------------");

            
        //q4
            book.Genre = Genre.Science;
            Console.WriteLine(book.Genre);

            Console.WriteLine("----------------");

        //q5
            Console.WriteLine((int)Genre.Fiction);
            Console.WriteLine((int)Genre.NonFiction);
            Console.WriteLine((int)Genre.Science);

            Console.WriteLine("----------------");


        //q6
            int genreNumber = 1;
            Genre genre = (Genre)genreNumber;
            Console.WriteLine(genre);

            Console.WriteLine("----------------");

        //q7
            Genre myGenre = Genre.Fiction;
            string genreString = myGenre.ToString();
            Console.WriteLine(genreString);

            Console.WriteLine("----------------");


        //q8
            string genreText = "Science";
            Genre parsedGenre = (Genre)Enum.Parse(typeof(Genre), genreText);
            Console.WriteLine(parsedGenre);

            Console.WriteLine("----------------");

        // q9
            string invalidGenre = "Mystery";

            if (Enum.TryParse(invalidGenre, out Genre result))
            {
                Console.WriteLine(result);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }                

        }

        // q10
        static void PrintWelcomeMessage()
        {
            Console.WriteLine("Welcome to the Library!");
        }

        // q11
        static void PrintBookTitle(string title)
        {
            Console.WriteLine("Book title: " + title);
        }


    }


       enum Genre
    {
        Fiction,
        NonFiction,
        Science
    }

    class Book
    {
        // Q1
        private string password = "secret";

        // Q2
        internal int copiesInStock = 5;

        // Q3
        public string Title;

        // Q4
        public Genre Genre { get; set; }

    }

}
