namespace assignment.adv04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var books = new List<Book>
        {
            new Book("123", "C# Basics", new[] { "John", "Jane" }, new DateTime(2021, 1, 1), 199.99m),
            new Book("456", "OOP Concepts", new[] { "Alice" }, new DateTime(2022, 5, 15), 149.50m),
            new Book("789", "Advanced C#", new[] { "Bob", "Charlie" }, new DateTime(2023, 10, 10), 299.99m),
        };

            Console.WriteLine(" Using User-defined Delegate (Title)");
            libraryengine.ProcessBooks(books, new BookDelegate(BookFunction.gettitle));

            Console.WriteLine("\n Using Anonymous Method (ISBN)");
            libraryengine.ProcessBookswithFunc(books, delegate (Book b) { return b.ISBN; });

            Console.WriteLine("\nUsing Lambda Expression (Publication Date)");
            libraryengine.ProcessBookswithFunc(books, b => b.publicationdate.ToShortDateString());
        }
    }

}
    

