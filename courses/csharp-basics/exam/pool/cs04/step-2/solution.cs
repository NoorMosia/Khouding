using System;
class Program
{
    static void Main()
    {
        int n = int.Parse(Console.ReadLine());
        int subtotal = 0;
        for (int i = 0; i < n; i++)
        {
            string name = Console.ReadLine();
            int price   = int.Parse(Console.ReadLine());
            subtotal   += price;
            Console.WriteLine($"{name}: {price}");
        }
        Console.WriteLine($"Running total: {subtotal}");
    }
}
