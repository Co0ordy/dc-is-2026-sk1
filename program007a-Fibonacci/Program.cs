using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("***********************************");
        Console.WriteLine("************ Fibonacci ************");
        Console.WriteLine("***********************************");
        Console.WriteLine("************* Cordy ***************");
        Console.WriteLine("***********************************");
        Console.WriteLine();


        int a = 0;
        int b = 1;

        Console.Write("Fibonacciho posloupnost - zadejte počet členů: ");
        int n = int.Parse(Console.ReadLine());
        Console.WriteLine("Fibonacciho posloupnost:");
        Console.Write(a + " " + b + " ");
        for (int i = 2; i < n; i++)
        {
            int c = a + b;
            Console.Write(c + " ");
            a = b;
            b = c;
        }
        Console.WriteLine();
    }
}
