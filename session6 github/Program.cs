using session6_github.Enum;

namespace session6_github
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1,Q2,Q3

            Book b1 = new Book();
            //  Console.WriteLine(b1.password); error cause of it is private is accessible within the same class
            Console.WriteLine(b1.copiesInStock);//yes it compile as the internal is accessible within the same project
            b1.title = "Programming";

            Console.WriteLine(b1.title);
            #endregion
            #region Q4 ,Q5,Q6,Q7,Q8,Q9
            Book b2 = new Book();//q4
            b2.gener = Enum.Gener.science;
            Console.WriteLine(b2.gener);
            Console.WriteLine((int )Gener.fiction);//q5
            Console.WriteLine((int)Gener.nonfiction);
            Console.WriteLine((int)Gener.science);
            int genreNumber = 1;//q6
            Gener g1 = (Gener)genreNumber;
            Console.WriteLine(g1);
            Gener g2 = Gener.fiction;//q7
            Gener.fiction.ToString();
            Console.WriteLine(Gener.fiction);

            string genreText = "science"; // q8
            Gener parsedGenre = (Gener)System.Enum.Parse(typeof(Gener), genreText, ignoreCase: true);
            Console.WriteLine(parsedGenre);
            string genreText2 = "Mystery";//q9

            if (System.Enum.TryParse<Gener>(genreText, ignoreCase: true, out Gener parsedGenre2))
            {
                Console.WriteLine(parsedGenre2);
            }
            else
            {
                Console.WriteLine("Unknown genre");
            }

            //Gener g1 = Gener.fiction;
            //g1 = (Gener)Gener.fiction;
            //Console.WriteLine(g1);
            //Console.WriteLine(Gener.fiction);
            //Console.WriteLine(Gener.nonfiction);




            #endregion
            #region Q7
            //Genre g2 = Genre.Fiction;
            #endregion
        }
    }
}
