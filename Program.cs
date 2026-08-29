using System;

class Program
{
    static void Main()
    {
        try
        {
            int result = 10 / 0;
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Cannot divide by zero");
        }
        finally
        {
            Console.WriteLine("Done");
        }
    }
}


int pages = 300;

double number = pages;

Console.WriteLine(number);


double price = 49.99;

int x = (int)price;