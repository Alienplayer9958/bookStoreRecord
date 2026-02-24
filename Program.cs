using System;
namespace bookStorerecord
{
    public record Bookstore(int ID, string Title, String Author, double Price);

    class Program
    {
        static void Main(string[] args)
        {
            Bookstore book1 = new Bookstore(1, "A Court of Thorns and Roses", "Sarah j. Maas", 12.99);
            Bookstore book2 = new Bookstore(2, "A Court of Mist and Fury", "Sarah J. Maas", 13.99);
            Bookstore book3 = new Bookstore(3, "A Court of Wings and Ruin", "Sarah J. Maas", 14.99);

            Console.WriteLine(book1);
            Console.WriteLine(book2);
            Console.WriteLine(book3);
        }
    }
}