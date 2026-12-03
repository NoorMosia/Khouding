using System;
class Program
{
    static void Main()
    {
        string name = Console.ReadLine();
        int price   = int.Parse(Console.ReadLine());
        Console.WriteLine($"{name}: {price}");
    }
}
