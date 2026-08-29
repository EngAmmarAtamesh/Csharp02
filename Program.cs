//using System;

//class Book
//{
//    public string Title;
//    public int Pages;
//}

//class Program
//{
//    static void Main()
//    {
//        Book book = new Book();

//        book.Title = "C# Programming";
//        book.Pages = 300;

//        object obj = book;

//        Console.WriteLine(obj);
//    }
//}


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
        Book book1 = new Book();

        book1.Title = "C# Programming";
        book1.Pages = 300;

        Book book2 = new Book();

        book2.Title = "C# Programming";
        book2.Pages = 300;

        Console.WriteLine(book1.ToString());
        Console.WriteLine(book1.Equals(book1));
        Console.WriteLine(book1.GetHashCode());
        Console.WriteLine(book1.GetType());
    }
}


int pages = "464";       // Compile-time error

int pages = 464;  // الصح

string text = "464";

int pages = Convert.ToInt32(text);    // أو لو الرقم جاي كنص: