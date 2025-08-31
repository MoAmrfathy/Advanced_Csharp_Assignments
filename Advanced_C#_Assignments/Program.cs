using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Advanced_Csharp_Assignments.Assignment03

{
    #region Book Class
    public class Book
    {
        public string ISBN { get; set; }
        public string Title { get; set; }
        public string[] Authors { get; set; }
        public DateTime PublicationDate { get; set; }
        public decimal Price { get; set; }

        public Book(string _ISBN, string _Title, string[] _Authors, DateTime _PublicationDate, decimal _Price)
        {
            ISBN = _ISBN;
            Title = _Title;
            Authors = _Authors;
            PublicationDate = _PublicationDate;
            Price = _Price;
        }

        public override string ToString()
        {
            return $"{Title} ({ISBN}) - {string.Join(", ", Authors)} | {PublicationDate.ToShortDateString()} | ${Price}";
        }
    }
    #endregion

    #region BookFunctions Class
    public class BookFunctions
    {
        public static string GetTitle(Book B) => B.Title;

        public static string GetAuthors(Book B) => string.Join(", ", B.Authors);

        public static string GetPrice(Book B) => B.Price.ToString("C");
    }
    #endregion

    #region LibraryEngine Class
    public class LibraryEngine
    {
        public delegate string BookDelegate(Book b);

        public static void ProcessBooks(List<Book> bList, BookDelegate fPtr)
        {
            foreach (Book B in bList)
            {
                Console.WriteLine(fPtr(B));
            }
        }

        public static void ProcessBooks(List<Book> bList, Func<Book, string> fPtr)
        {
            foreach (Book B in bList)
            {
                Console.WriteLine(fPtr(B));
            }
        }
    }
    #endregion

    #region Program Class (Demo)
    class Program
    {
        static void Main(string[] args)
        {
            List<Book> books = new List<Book>
            {
                new Book("111", "C# in Depth", new[] {"Jon Skeet"}, new DateTime(2019, 3, 23), 45.5m),
                new Book("222", "CLR via C#", new[] {"Jeffrey Richter"}, new DateTime(2012, 2, 14), 55.0m),
                new Book("333", "Pro ASP.NET Core", new[] {"Adam Freeman"}, new DateTime(2020, 6, 10), 60.0m),
            };

            Console.WriteLine("=== Using User Defined Delegate ===");
            LibraryEngine.ProcessBooks(books, new LibraryEngine.BookDelegate(BookFunctions.GetTitle));

            Console.WriteLine("\n=== Using BCL Delegate (Func<Book,string>) ===");
            LibraryEngine.ProcessBooks(books, new Func<Book, string>(BookFunctions.GetAuthors));

            Console.WriteLine("\n=== Using Anonymous Method (GetISBN) ===");
            LibraryEngine.ProcessBooks(books, new LibraryEngine.BookDelegate(delegate (Book b) { return b.ISBN; }));

            Console.WriteLine("\n=== Using Lambda Expression (GetPublicationDate) ===");
            LibraryEngine.ProcessBooks(books, new Func<Book, string>(b => b.PublicationDate.ToShortDateString()));

        }
    }
    #endregion
}
