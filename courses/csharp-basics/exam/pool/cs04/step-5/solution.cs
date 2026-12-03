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
        Console.WriteLine($"Subtotal: {subtotal}");
        int charge = subtotal * 15 / 100;
        int total  = subtotal + charge;
        Console.WriteLine($"Service charge: {charge}");
        Console.WriteLine($"Total: {total}");
        int diners = int.Parse(Console.ReadLine());
        int split  = total / diners;
        Console.WriteLine($"Per person: {split}");
    }
}
