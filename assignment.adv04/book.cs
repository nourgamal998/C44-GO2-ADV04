using System;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment.adv04
{

    public class Book
    {
        public string ISBN { get; set; }
        public string title { get; set; }
        public string[] authors { get; set; }
        public DateTime publicationdate { get; set; }
        public decimal price { get; set; }

        public Book(string isbn, string title, string[] authors, DateTime publicationDate, decimal price)
        {
            ISBN = isbn;
            this.title = title;
            this.authors = authors;
            this.publicationdate = publicationDate;
            this.price = price;
        }
        public override string ToString()
        {
            return $"ISBN: {ISBN}, Title: {title}, Authors: {string.Join(", ", authors)}, Publication Date: {publicationdate.ToShortDateString()}, Price: {price:C}";
        }

    }
    public class BookFunction
    {
        public static string gettitle(Book b)
        {
            return b.title;
        }
        public static string[] getauthors(Book b)
        {
         return (string[])b.authors;
        }
        public static decimal getprice(Book b)
        {
            return b.price;
        }
        
    }
   
        public delegate string BookDelegate(Book b);

    public class libraryengine
    {
        public static void ProcessBooks(List<Book> blist, BookDelegate fptr)
        {
            foreach (Book b in blist)
            {
                Console.WriteLine(fptr(b));
            }
        }

        public static void ProcessBookswithFunc(List<Book> blist, Func<Book, string> fptr)
        {
            foreach (Book b in blist)
            {
                Console.WriteLine(fptr(b));
            }

        }

    }
}