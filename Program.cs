using System;

class Book
{
    public string Title;
    public int Pages;
}

class Program
{
    static void Main()
    {
        Book book = new Book();

        book.Title = "C# Programming";
        book.Pages = 300;

        object obj = book;

        Console.WriteLine(obj);
    }
}
