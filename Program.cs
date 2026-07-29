using System.Text;

namespace ConsoleApp
{
    internal class Program
    {
             static void Main(string[] args)
        {
            // part1
            // q1
                Console.WriteLine("q1");

                string title = "clean code";
                string upperTitle = title.ToUpper();
                Console.WriteLine(title);
                Console.WriteLine(upperTitle.ToUpper());
       
           // ================== end q1 ==================

           // q2
                Console.WriteLine("q2");

                string title1 = "Clean Code";
                string title2 = "Clean Code";

                Console.WriteLine(object.ReferenceEquals(title1, title2));


           // ================== end q2 ==================     
           // ================== end part1 ==================  

           // part2
           // q3  

           Console.WriteLine("q3");


            StringBuilder sb = new StringBuilder();

            sb.Append("Book List");
            sb.Append(" - Updated");

            Console.WriteLine(sb);

            // ================== end q3 ==================

            // q4
            Console.WriteLine("q4");

            sb.Replace("Book List", "Library");

            Console.WriteLine(sb);

            // ================== end q4 ==================
            // ================== end part2 ==================

            // part3
            // q5
            Console.WriteLine("q5");

            string titleQ5 = "Clean Code";
            int pages = 464;

            string resultQ5 = "Book: " + titleQ5 + ", Pages: " + pages;

            Console.WriteLine(resultQ5);

            // ================== end q5 ==================


            // q6
            Console.WriteLine("q6");

            string resultQ6 = $"Book: {titleQ5}, Pages: {pages}";

            Console.WriteLine(resultQ6);
            // ================== end q6 ==================

            // q7
            Console.WriteLine("q7");

            string resultQ7 = string.Format("Book: {0}, Pages: {1}", titleQ5, pages);

            Console.WriteLine(resultQ7);
            // ================== end q7 ==================
            // ================== end part3 ==================  


            // part4
            // q8

            Console.WriteLine("q8");

            int? pagesQ8 = null;

            Console.WriteLine(pagesQ8 ?? 0);

            // ================== end q8 ==================

            // q9
            Console.WriteLine("q9");

            string? author = null;

            Console.WriteLine(author?.Length);

            // ================== end q9 ==================
            // ================= end part4 ==================


    

        }
    
    }

}